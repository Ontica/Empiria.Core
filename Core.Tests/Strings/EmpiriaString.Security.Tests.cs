/* Empiria Core  *********************************************************************************************
*                                                                                                            *
*  Module   : Empiria Core Tests                         Component : Test cases                              *
*  Assembly : Empiria.Core.Tests.dll                     Pattern   : Unit tests                              *
*  Type     : EmpiriaStringSecurityTests                 License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Unit tests for EmpiriaString.Security methods.                                                 *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/

using Xunit;

namespace Empiria.Tests.Strings {

  /// <summary>Unit tests for EmpiriaString.Security methods.</summary>
  public class EmpiriaStringSecurityTests {

    [Theory]
    [InlineData(null)]
    [InlineData(" ")]
    [InlineData("\t")]
    [InlineData("\r\n")]
    [InlineData("D'Angelo")]
    [InlineData("L'Oréal")]
    [InlineData("A = B")]
    [InlineData("100 = 100")]
    [InlineData("100 <> 200")]
    [InlineData("A AND B")]
    [InlineData("A OR B")]
    [InlineData("Importe > 1000")]
    [InlineData("Importe < 1000")]
    [InlineData("Importe >= 1000")]
    [InlineData("Importe <= 1000")]
    [InlineData("IVA = 16%")]
    [InlineData("Microsoft SQL Server")]
    [InlineData("Oracle Database")]
    [InlineData("JavaScript")]
    [InlineData("HTML")]
    [InlineData("https://www.example.com")]
    [InlineData("usuario@example.com")]
    [InlineData("RFC: ABC123456XXX")]
    [InlineData("C:\\Documents\\Facturas")]
    [InlineData("Contrato 2026/001")]
    [InlineData("Servicios de desarrollo de software")]
    public void Should_Accept_Common_Business_Text(string source) {

      Assert.True(EmpiriaString.IsSafe(source));
      Assert.False(EmpiriaString.IsUnsafe(source));
    }


    [Theory]
    [InlineData("Unión de trabajadores")]
    [InlineData("UNION")]
    [InlineData("SELECT")]
    [InlineData("GRANT")]
    [InlineData("REVOKE")]
    [InlineData("EXECUTE")]
    [InlineData("IMMEDIATE")]
    [InlineData("DROP")]
    [InlineData("CREATE")]
    [InlineData("ALTER")]
    [InlineData("DBMS_SQL")]
    [InlineData("UTL_HTTP")]
    [InlineData("O'Connor")]
    [InlineData("X = X")]
    [InlineData("Importe = 1500")]
    [InlineData("Factura 123 -- Cancelada")]
    [InlineData("Administración de permisos de usuarios")]
    [InlineData("Mantenimiento de bases de datos Oracle")]
    [InlineData("Adquisición de licencias de SQL Server")]
    [InlineData("Servicios de administración de infraestructura")]
    [InlineData("Creación de tablas de amortización")]
    [InlineData("Eliminación de registros duplicados")]
    [InlineData("Actualización de información contable")]
    [InlineData("Transferencia de recursos financieros")]
    [InlineData("Pago de servicios de telecomunicaciones")]
    public void Should_Accept_Legitimate_Text(string source) {

      Assert.True(EmpiriaString.IsSafe(source));
      Assert.False(EmpiriaString.IsUnsafe(source));
    }


    [Theory]
    [InlineData("")]
    [InlineData("O'Connor")]
    [InlineData("X = X")]
    [InlineData("Importe = 1500")]
    [InlineData("Factura 123 -- Cancelada")]
    [InlineData("Pago de servicios")]
    [InlineData("Adquisición de bienes y servicios")]
    public void Should_Accept_Safe_Input(string source) {

      Assert.True(EmpiriaString.IsSafe(source));
      Assert.False(EmpiriaString.IsUnsafe(source));
    }


    [Theory]
    [InlineData("EXECUTE IMMEDIATE")]
    [InlineData("execute immediate")]
    [InlineData("Execute Immediate")]
    [InlineData("EXECUTE   IMMEDIATE")]
    [InlineData("EXECUTE\tIMMEDIATE")]
    [InlineData("EXECUTE\nIMMEDIATE")]
    public void Should_Detect_Unsafe_Dynamic_Execution(string source) {

      Assert.True(EmpiriaString.IsUnsafe(source));
      Assert.False(EmpiriaString.IsSafe(source));
    }


    [Theory]
    [InlineData("DROP TABLE PRUEBA")]
    [InlineData("CREATE DATABASE PRUEBA")]
    [InlineData("ALTER TABLE PRUEBA")]
    [InlineData("DROP SYNONYM PRUEBA")]
    [InlineData("CREATE USER PRUEBA")]
    [InlineData("ALTER ROLE PRUEBA")]
    [InlineData("DROP CREDENTIAL PRUEBA")]
    [InlineData("CREATE TABLESPACE PRUEBA")]
    [InlineData("DROP MATERIALIZED VIEW PRUEBA")]
    [InlineData("CREATE PACKAGE BODY PRUEBA")]
    [InlineData("DROP DATABASE LINK PRUEBA")]
    [InlineData("drop table prueba")]
    [InlineData("Drop Table Prueba")]
    public void Should_Detect_Unsafe_DDL_Statements(string source) {

      Assert.True(EmpiriaString.IsUnsafe(source));
      Assert.False(EmpiriaString.IsSafe(source));
    }


    [Theory]
    [InlineData("<script>")]
    [InlineData("</script>")]
    [InlineData("<SCRIPT>")]
    [InlineData("<iframe>")]
    [InlineData("<object>")]
    [InlineData("<embed>")]
    [InlineData("<svg>")]
    [InlineData("<img>")]
    [InlineData("<style>")]
    [InlineData("<form>")]
    [InlineData("<input>")]
    [InlineData("<button>")]
    [InlineData("<html>")]
    [InlineData("<body>")]
    [InlineData("javascript:")]
    [InlineData("vbscript:")]
    [InlineData("data:text/html")]
    public void Should_Detect_Unsafe_Html_And_Scripts(string source) {

      Assert.True(EmpiriaString.IsUnsafe(source));
      Assert.False(EmpiriaString.IsSafe(source));
    }


    [Theory]
    [InlineData("1298347' and 143=143 -- '")]
    [InlineData("HOLA' AND truncate TABLE PRUEBA --")]
    public void Should_Detect_Unsafe_Input(string source) {

      Assert.True(EmpiriaString.IsUnsafe(source));
      Assert.False(EmpiriaString.IsSafe(source));
    }


    [Theory]
    [InlineData("DBMS_SQL.")]
    [InlineData("DBMS_LOCK.")]
    [InlineData("DBMS_SCHEDULER.")]
    [InlineData("DBMS_PIPE.")]
    [InlineData("UTL_HTTP.")]
    [InlineData("UTL_TCP.")]
    [InlineData("UTL_FILE.")]
    [InlineData("UTL_INADDR.")]
    [InlineData("dbms_sql.")]
    [InlineData("utl_http.")]
    [InlineData("DBMS_SQL .")]
    [InlineData("UTL_FILE .")]
    public void Should_Detect_Unsafe_Oracle_Packages(string source) {

      Assert.True(EmpiriaString.IsUnsafe(source));
      Assert.False(EmpiriaString.IsSafe(source));
    }


    [Theory]
    [InlineData("GRANT SELECT TO PRUEBA")]
    [InlineData("GRANT EXECUTE TO PRUEBA")]
    [InlineData("GRANT ALL PRIVILEGES TO PRUEBA")]
    [InlineData("REVOKE SELECT FROM PRUEBA")]
    [InlineData("REVOKE EXECUTE FROM PRUEBA")]
    [InlineData("grant select to prueba")]
    [InlineData("revoke select from prueba")]
    public void Should_Detect_Unsafe_Permission_Statements(string source) {

      Assert.True(EmpiriaString.IsUnsafe(source));
      Assert.False(EmpiriaString.IsSafe(source));
    }


    [Theory]
    [InlineData("UNION SELECT")]
    [InlineData("UNION ALL SELECT")]
    [InlineData("UNION DISTINCT SELECT")]
    [InlineData("union select")]
    [InlineData("Union All Select")]
    [InlineData("UNION   ALL   SELECT")]
    [InlineData("UNION\tSELECT")]
    [InlineData("UNION\nSELECT")]
    public void Should_Detect_Unsafe_Union_Statements(string source) {

      Assert.True(EmpiriaString.IsUnsafe(source));
      Assert.False(EmpiriaString.IsSafe(source));
    }


    [Fact]
    public void Should_Evaluate_Concurrent_Requests() {

      System.Threading.Tasks.Parallel.For(0, 1000, i => {

        Assert.True(
          EmpiriaString.IsSafe("Pago de servicios")
        );

        Assert.True(
          EmpiriaString.IsUnsafe("UNION SELECT")
        );

      });
    }


    [Fact]
    public void Should_Not_Throw_When_Input_Is_Safe() {

      EmpiriaString.EnsureIsSafe(
        "Pago de servicios",
        "Security test"
      );
    }

  }  // class EmpiriaStringSecurityTests

}  // namespace Empiria.Tests.Strings
