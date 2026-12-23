/* Empiria Core  *********************************************************************************************
*                                                                                                            *
*  Module   : Empiria Core Tests                         Component : Test cases                              *
*  Assembly : Empiria.Core.Tests.dll                     Pattern   : Unit tests                              *
*  Type     : EmpiriaStringSecurityTests                 License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Unit tests for EmpiriaString.Security methods.                                                 *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/

using System.Diagnostics;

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
    [InlineData(100)]
    [InlineData(1000)]
    [InlineData(10000)]
    public void Should_Accept_Large_Business_Text(int repetitions) {

      const string text =
        "Pago de servicios de mantenimiento. " +
        "Factura 2026/001. Importe = $1,500.00. " +
        "Proveedor O'Connor & Asociados. ";

      var builder = new System.Text.StringBuilder();

      for (int i = 0; i < repetitions; i++) {
        builder.Append(text);
      }

      string source = builder.ToString();

      Assert.True(EmpiriaString.IsSafe(source));
      Assert.False(EmpiriaString.IsUnsafe(source));
    }


    [Theory]
    [InlineData(100)]
    [InlineData(1000)]
    [InlineData(10000)]
    public void Should_Accept_Large_Json_Body(int repetitions) {

      var builder = new System.Text.StringBuilder();

      builder.Append("[");

      for (int i = 0; i < repetitions; i++) {

        if (i > 0) {
          builder.Append(",");
        }

        builder.Append(
          "{\"concept\":\"Pago de servicios\"," +
          "\"amount\":1500.00," +
          "\"reference\":\"2026/001\"}"
        );
      }

      builder.Append("]");

      string source = builder.ToString();

      Assert.True(EmpiriaString.IsSafe(source));
      Assert.False(EmpiriaString.IsUnsafe(source));
    }


    [Theory]
    [InlineData(1000)]
    [InlineData(10000)]
    [InlineData(100000)]
    [InlineData(1000000)]
    public void Should_Accept_Large_Legitimate_Text(int length) {

      string source = new string('A', length);

      Assert.True(EmpiriaString.IsSafe(source));
      Assert.False(EmpiriaString.IsUnsafe(source));
    }


    [Theory]
    [InlineData("GetFunction()")]
    [InlineData("CalculateFunction()")]
    [InlineData("MathFunction(x)")]
    [InlineData("GetSub()")]
    [InlineData("CalculateSub()")]
    [InlineData("GetAlert()")]
    [InlineData("SendAlert()")]
    [InlineData("CreateAlert()")]
    [InlineData("MathExpression(x)")]
    [InlineData("RegularExpression(x)")]
    [InlineData("BuildExpression()")]
    [InlineData("GetExpression()")]
    [InlineData("documentHref = referencia")]
    [InlineData("referenceHref = documento")]
    [InlineData("GetBenchmark()")]
    [InlineData("RunBenchmark()")]
    [InlineData("GetSleep()")]
    [InlineData("DeepSleep()")]
    [InlineData("WaitFor DelayTime")]
    [InlineData("Functionality")]
    [InlineData("Functional sizing")]
    [InlineData("Alertas presupuestales")]
    [InlineData("Benchmark de productividad")]
    [InlineData("Evaluación de expresiones matemáticas")]
    [InlineData("Suscripción a servicios")]
    public void Should_Accept_Legitimate_Function_Names(string source) {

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
    [InlineData("online = true")]
    [InlineData("online=true")]
    [InlineData("one = 1")]
    [InlineData("only = 100")]
    [InlineData("onboarding = pendiente")]
    [InlineData("onboardingStatus = completed")]
    [InlineData("onSite = true")]
    [InlineData("onTime = false")]
    [InlineData("onHold = true")]
    [InlineData("onAccount = 1500")]
    [InlineData("JavaScript")]
    [InlineData("TypeScript")]
    [InlineData("Desarrollo de aplicaciones HTML")]
    [InlineData("Capacitación en JavaScript")]
    [InlineData("data:image/png")]
    [InlineData("data:image/jpeg")]
    [InlineData("data:application/pdf")]
    [InlineData("data:text/plain")]
    [InlineData("metadata: información adicional")]
    [InlineData("document.data: información")]
    [InlineData("Importe < 1000")]
    [InlineData("Importe > 1000")]
    [InlineData("A & B")]
    [InlineData("Proveedor & Asociados")]
    [InlineData("Microsoft .NET")]
    public void Should_Accept_Legitimate_Technical_Text(string source) {

      Assert.True(EmpiriaString.IsSafe(source));
      Assert.False(EmpiriaString.IsUnsafe(source));
    }


    [Theory]
    [InlineData("José")]
    [InlineData("Jose\u0301")]
    [InlineData("México")]
    [InlineData("Me\u0301xico")]
    [InlineData("España")]
    [InlineData("Espan\u0303a")]
    [InlineData("Übersicht")]
    [InlineData("U\u0308bersicht")]
    [InlineData("François")]
    [InlineData("São Paulo")]
    [InlineData("北京")]
    [InlineData("東京")]
    [InlineData("Αθήνα")]
    [InlineData("Москва")]
    [InlineData("₹ 1,500")]
    [InlineData("€ 2,000")]
    [InlineData("£ 3,000")]
    [InlineData("Pago — factura 123")]
    [InlineData("Proveedor\u00A0Internacional")]
    [InlineData("Importe ≤ 1000")]
    [InlineData("Importe ≥ 1000")]
    [InlineData("Importe ≠ 0")]
    [InlineData("Temperatura: 25 °C")]
    [InlineData("Superficie: 100 m²")]
    [InlineData("Volumen: 200 m³")]
    public void Should_Accept_Legitimate_Unicode_Text(string source) {

      Assert.True(EmpiriaString.IsSafe(source));
      Assert.False(EmpiriaString.IsUnsafe(source));
    }


    [Theory]
    [InlineData(' ', 100000)]
    [InlineData('\'', 100000)]
    [InlineData('"', 100000)]
    [InlineData('-', 100000)]
    [InlineData('=', 100000)]
    [InlineData('(', 100000)]
    [InlineData(')', 100000)]
    [InlineData('%', 100000)]
    [InlineData('<', 100000)]
    [InlineData('>', 100000)]
    public void Should_Accept_Repeated_Special_Characters(char character, int length) {

      string source = new string(character, length);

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
    [InlineData("O'Brien")]
    [InlineData("D'Angelo & Asociados")]
    [InlineData("McDonald's")]
    [InlineData("AT&T")]
    [InlineData("Johnson & Johnson")]
    [InlineData("L'Oréal México")]
    [InlineData("'A' = 'A'")]
    [InlineData("'A' <> 'B'")]
    [InlineData("A AND B")]
    [InlineData("A OR B")]
    [InlineData("Research and Development")]
    [InlineData("Terms and Conditions")]
    [InlineData("Oil and Gas")]
    [InlineData("Standard and Poor's")]
    [InlineData("Rock 'n' Roll")]
    [InlineData("Factura -- Pendiente de revisión")]
    [InlineData("Contrato -- Anexo técnico")]
    [InlineData("Observaciones /* revisión pendiente */")]
    [InlineData("Documento; anexo; comprobante")]
    [InlineData("Precio unitario = $1,500.00")]
    [InlineData("Descuento del 10%")]
    [InlineData("IVA 16% + subtotal")]
    [InlineData("Importe <> 0")]
    [InlineData("A/B = C")]
    [InlineData("Costo-beneficio")]
    [InlineData("Compra de monitor de 27\"")]
    [InlineData("Servicio de mantenimiento (2026)")]
    [InlineData("Cuenta 6.05.01.01")]
    [InlineData("Referencia: 001-2026/12")]
    [InlineData("Pago a proveedor: O'Connor; factura 123")]
    public void Should_Accept_Text_With_Special_Characters(string source) {

      Assert.True(EmpiriaString.IsSafe(source));
      Assert.False(EmpiriaString.IsUnsafe(source));
    }


    [Theory]
    [InlineData(1000)]
    [InlineData(10000)]
    [InlineData(100000)]
    public void Should_Detect_Unsafe_Content_In_Large_Text(int length) {

      string text = new string('A', length);
      const string unsafeText = " UNION SELECT ";

      Assert.True(
        EmpiriaString.IsUnsafe(unsafeText + text)
      );

      Assert.True(
        EmpiriaString.IsUnsafe(text + unsafeText + text)
      );

      Assert.True(
        EmpiriaString.IsUnsafe(text + unsafeText)
      );
    }

    [Theory]
    [InlineData("México UNION SELECT")]
    [InlineData("José DROP TABLE PRUEBA")]
    [InlineData("España <script>")]
    [InlineData("São Paulo javascript:")]
    [InlineData("北京 EXECUTE IMMEDIATE")]
    public void Should_Detect_Unsafe_Content_In_Unicode_Text(string source) {

      Assert.True(EmpiriaString.IsUnsafe(source));
      Assert.False(EmpiriaString.IsSafe(source));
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
    [InlineData("onload=")]
    [InlineData("onerror=")]
    [InlineData("onclick=")]
    [InlineData("onmouseover=")]
    [InlineData("onfocus=")]
    [InlineData("onblur=")]
    [InlineData("onsubmit=")]
    [InlineData("onkeydown=")]
    [InlineData("oninput=")]
    [InlineData("onanimationstart=")]
    [InlineData("ontransitionend=")]
    [InlineData("onpointerdown=")]
    [InlineData("ONCLICK=")]
    [InlineData("onerror =")]
    [InlineData("onload\t=")]
    public void Should_Detect_Unsafe_Event_Attributes(string source) {

      Assert.True(EmpiriaString.IsUnsafe(source));
      Assert.False(EmpiriaString.IsSafe(source));
    }


    [Theory]
    [InlineData("javascript:")]
    [InlineData("JAVASCRIPT:")]
    [InlineData("javascript :")]
    [InlineData("vbscript:")]
    [InlineData("VBScript :")]
    [InlineData("data:text/html")]
    [InlineData("data: text/html")]
    [InlineData("data : text/html")]
    [InlineData("data:application/xhtml+xml")]
    public void Should_Detect_Unsafe_Executable_Protocols(string source) {

      Assert.True(EmpiriaString.IsUnsafe(source));
      Assert.False(EmpiriaString.IsSafe(source));
    }


    [Theory]
    [InlineData("function(")]
    [InlineData("function (")]
    [InlineData("FUNCTION(")]
    [InlineData("sub(")]
    [InlineData("alert(")]
    [InlineData("alert (")]
    [InlineData("href=")]
    [InlineData("href =")]
    [InlineData("expression(")]
    [InlineData("benchmark(")]
    [InlineData("sleep(")]
    [InlineData("waitfor delay")]
    [InlineData("WAITFOR DELAY")]
    public void Should_Detect_Unsafe_Functions_And_Expressions(string source) {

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
    [InlineData("TEST' AND 'A' = 'A'")]
    [InlineData("TEST' OR 'A' = 'B'")]
    [InlineData("TEST' and 'ABC' = 'ABC'")]
    [InlineData("TEST' AND 'A' <> 'B'")]
    [InlineData("TEST' AND 'A' != 'B'")]
    public void Should_Detect_Unsafe_String_Comparisons(string source) {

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


    [Theory]
    [InlineData("José", "Jose\u0301")]
    [InlineData("México", "Me\u0301xico")]
    [InlineData("España", "Espan\u0303a")]
    [InlineData("Übersicht", "U\u0308bersicht")]
    public void Should_Evaluate_Equivalent_Unicode_Text(string first, string second) {

      Assert.Equal(EmpiriaString.IsUnsafe(first),
                   EmpiriaString.IsUnsafe(second));

      Assert.Equal(EmpiriaString.IsSafe(first),
                   EmpiriaString.IsSafe(second));
    }


    [Theory]
    [InlineData(1000)]
    [InlineData(10000)]
    [InlineData(100000)]
    [InlineData(1000000)]
    public void Should_Evaluate_Large_Text_Within_Reasonable_Time(int length) {

      string source = new string('A', length);

      // Warm up
      EmpiriaString.IsSafe("Pago de servicios");

      var stopwatch = Stopwatch.StartNew();

      bool isSafe = EmpiriaString.IsSafe(source);

      stopwatch.Stop();

      Assert.True(isSafe);

      Assert.True(
        stopwatch.ElapsedMilliseconds < 2000,
        $"Length: {length:N0}. " +
        $"Elapsed: {stopwatch.ElapsedMilliseconds:N0} ms."
      );
    }


    [Fact]
    public void Should_Not_Throw_When_Input_Is_Safe() {

      EmpiriaString.EnsureIsSafe(
        "Pago de servicios",
        "Security test"
      );
    }


    [Fact]
    public void Should_Reject_Invalid_Unicode_Text() {

      string source = new string((char) 0xD800, 1);

      Assert.True(EmpiriaString.IsUnsafe(source));
      Assert.False(EmpiriaString.IsSafe(source));
    }

  }  // class EmpiriaStringSecurityTests

}  // namespace Empiria.Tests.Strings
