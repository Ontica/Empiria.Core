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

  }  // class EmpiriaStringSecurityTests

}  // namespace Empiria.Tests.Strings
