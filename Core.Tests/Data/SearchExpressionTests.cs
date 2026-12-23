/* Empiria Core  *********************************************************************************************
*                                                                                                            *
*  Module   : Empiria Core Tests                         Component : Test cases                              *
*  Assembly : Empiria.Core.Tests.dll                     Pattern   : Unit tests                              *
*  Type     : SearchExpressionTests                      License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Unit tests for SearchExpression methods.                                                       *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;

using Xunit;

namespace Empiria.Tests.Data {

  /// <summary>Unit tests for SearchExpression methods.</summary>
  public class SearchExpressionTests {

    #region General filters

    [Fact]
    public void Should_Build_All_Records_Filter() {

      Assert.Equal("(1 = 1)", SearchExpression.AllRecordsFilter);
    }


    [Fact]
    public void Should_Build_No_Records_Filter() {

      Assert.Equal("(1 = 0)", SearchExpression.NoRecordsFilter);
    }

    #endregion General filters

    #region Like expressions

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("\t")]
    public void Should_Return_Empty_Filter_For_Empty_Text(string value) {

      string filter = SearchExpression.ParseLike("FIELD", value);

      Assert.Equal(string.Empty, filter);
    }


    [Theory]
    [InlineData("Pruebas", "(FIELD LIKE '%Pruebas%')")]
    [InlineData("Servicios financieros", "(FIELD LIKE '%Servicios financieros%')")]
    [InlineData("México", "(FIELD LIKE '%México%')")]
    [InlineData("6.05", "(FIELD LIKE '%6.05%')")]
    [InlineData("ABC%", "(FIELD LIKE '%ABC%%')")]
    [InlineData("A_B", "(FIELD LIKE '%A_B%')")]
    [InlineData("100%", "(FIELD LIKE '%100%%')")]
    [InlineData("2026/001", "(FIELD LIKE '%2026/001%')")]
    public void Should_Build_Like_Expression(string value, string expected) {

      string filter = SearchExpression.ParseLike("FIELD", value);

      Assert.Equal(expected, filter);
    }


    [Fact]
    public void Should_Preserve_Qualified_Field_Name() {

      string filter = SearchExpression.ParseLike("T.FIELD", "ABC");

      Assert.Equal("(T.FIELD LIKE '%ABC%')", filter);
    }


    [Fact]
    public void Should_Preserve_Explicit_Like_Patterns() {

      string[] values = { "6.05%", "%ABC", "%XYZ%" };

      string filter = SearchExpression.ParseLike("FIELD", values);

      Assert.Equal("(FIELD LIKE '6.05%' OR FIELD LIKE '%ABC' OR FIELD LIKE '%XYZ%')", filter);
    }


    [Fact]
    public void Should_Not_Add_Wildcards_To_Like_Patterns() {

      string[] values = { "ABC" };

      string filter = SearchExpression.ParseLike("FIELD", values);

      Assert.Equal("(FIELD LIKE 'ABC')", filter);
    }


    [Fact]
    public void Should_Ignore_Empty_Like_Patterns() {

      string[] values = { "", " ", "ABC%", "", "XYZ%" };

      string filter = SearchExpression.ParseLike("FIELD", values);

      Assert.Equal("(FIELD LIKE 'ABC%' OR FIELD LIKE 'XYZ%')", filter);
    }


    [Fact]
    public void Should_Return_Empty_Filter_For_Empty_Pattern_Collection() {

      string filter = SearchExpression.ParseLike("FIELD", Array.Empty<string>());

      Assert.Equal(string.Empty, filter);
    }

    #endregion Like expressions

    #region Keyword expressions

    [Fact]
    public void Should_Build_And_Like_Expression() {

      string filter = SearchExpression.ParseAndLike("KEYWORDS", "Pruebas México");

      Assert.Equal("((KEYWORDS LIKE '%pruebas%') AND (KEYWORDS LIKE '%mexico%'))", filter);
    }


    [Fact]
    public void Should_Build_And_Like_Keywords_Expression() {

      string filter = SearchExpression.ParseAndLikeKeywords("KEYWORDS", "Pruebas México");

      Assert.Equal("((KEYWORDS LIKE '%pruebas%') AND (KEYWORDS LIKE '%mexico%'))", filter);
    }


    [Fact]
    public void Should_Build_Or_Like_Keywords_Expression() {

      string filter = SearchExpression.ParseOrLikeKeywords("KEYWORDS", "Pruebas México");

      Assert.Equal("((KEYWORDS LIKE '%pruebas%') OR (KEYWORDS LIKE '%mexico%'))", filter);
    }


    [Fact]
    public void Should_Preserve_Noise_Words_When_Requested() {

      string filter = SearchExpression.ParseAndLikeWithNoiseWords("KEYWORDS", "Empresa de México");

      Assert.Equal("((KEYWORDS LIKE '%empresa%') AND " +
                    "(KEYWORDS LIKE '%de%') AND " +
                    "(KEYWORDS LIKE '%mexico%'))", filter);
    }


    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Should_Return_Empty_Filter_For_Empty_Keywords(string value) {

      Assert.Equal(string.Empty,
        SearchExpression.ParseAndLike("KEYWORDS", value));

      Assert.Equal(string.Empty,
        SearchExpression.ParseAndLikeKeywords("KEYWORDS", value));

      Assert.Equal(string.Empty,
        SearchExpression.ParseOrLikeKeywords("KEYWORDS", value));

      Assert.Equal(string.Empty,
        SearchExpression.ParseAndLikeWithNoiseWords("KEYWORDS", value));
    }

    #endregion Keyword expressions

    #region Equality expressions

    [Theory]
    [InlineData("Pruebas", "(FIELD = 'pruebas')")]
    [InlineData("México", "(FIELD = 'mexico')")]
    [InlineData("ABC", "(FIELD = 'abc')")]
    public void Should_Build_Normalized_Text_Equality(string value, string expected) {

      string filter = SearchExpression.ParseEquals("FIELD", value);

      Assert.Equal(expected, filter);
    }


    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(12345)]
    public void Should_Build_Integer_Equality(int value) {

      string filter = SearchExpression.ParseEquals("FIELD", value);

      Assert.Equal($"(FIELD = {value})", filter);
    }


    [Fact]
    public void Should_Build_Text_Inequality() {

      string filter = SearchExpression.ParseDistinct("FIELD", "México");

      Assert.Equal("(FIELD <> 'mexico')", filter);
    }


    [Fact]
    public void Should_Build_Integer_Inequality() {

      string filter = SearchExpression.ParseDistinct("FIELD", 1500);

      Assert.Equal("(FIELD <> 1500)", filter);
    }

    #endregion Equality expressions

    #region Set expressions

    [Fact]
    public void Should_Build_Empty_Integer_Set() {

      string filter = SearchExpression.ParseInSet("FIELD", Array.Empty<int>());

      Assert.Equal(string.Empty, filter);
    }


    [Fact]
    public void Should_Build_Empty_Long_Set() {

      string filter = SearchExpression.ParseInSet("FIELD", Array.Empty<long>());

      Assert.Equal(string.Empty, filter);
    }


    [Fact]
    public void Should_Build_Empty_Text_Set() {

      string filter = SearchExpression.ParseInSet("FIELD", Array.Empty<string>());

      Assert.Equal(string.Empty, filter);
    }


    [Fact]
    public void Should_Build_Single_Integer_As_Equality() {

      string filter = SearchExpression.ParseInSet("FIELD", new[] { 15 });

      Assert.Equal("(FIELD = 15)", filter);
    }


    [Fact]
    public void Should_Build_Single_Text_As_Equality() {

      string filter = SearchExpression.ParseInSet("FIELD", new[] { "ABC" });

      Assert.Equal("(FIELD = 'ABC')", filter);
    }


    [Fact]
    public void Should_Build_Integer_Set() {

      string filter = SearchExpression.ParseInSet("FIELD", new[] { 1, 2, 3 });

      Assert.Equal("(FIELD IN (1, 2, 3))", filter);
    }


    [Fact]
    public void Should_Build_Integer_Enumerable_Set() {

      IEnumerable<int> values = new List<int> { 1, 2, 3 };

      string filter = SearchExpression.ParseInSet("FIELD", values);

      Assert.Equal("(FIELD IN (1, 2, 3))", filter);
    }


    [Fact]
    public void Should_Build_Long_Set() {

      long[] values = { 3000000000L, 4000000000L };

      string filter = SearchExpression.ParseInSet("FIELD", values);

      Assert.Equal("(FIELD IN (3000000000, 4000000000))", filter);
    }


    [Fact]
    public void Should_Preserve_Negative_Integer_Values_In_Set() {

      string filter = SearchExpression.ParseInSet("FIELD", new[] { -1, 0, 1 });

      Assert.Equal("(FIELD IN (-1, 0, 1))", filter);
    }


    [Fact]
    public void Should_Build_Text_Set() {

      string[] values = { "ABC", "XYZ", "México", "6.05" };

      string filter = SearchExpression.ParseInSet("FIELD", values);

      Assert.Equal("(FIELD IN ('ABC', 'XYZ', 'México', '6.05'))", filter);
    }


    [Fact]
    public void Should_Preserve_Set_Value_Order() {

      string filter = SearchExpression.ParseInSet("FIELD", new[] { 3, 1, 2 });

      Assert.Equal("(FIELD IN (3, 1, 2))", filter);
    }


    [Fact]
    public void Should_Preserve_Duplicate_Set_Values() {

      string filter = SearchExpression.ParseInSet("FIELD", new[] { 1, 1, 2 });

      Assert.Equal("(FIELD IN (1, 1, 2))", filter);
    }


    [Theory]
    [InlineData(799)]
    [InlineData(800)]
    [InlineData(801)]
    [InlineData(1600)]
    [InlineData(1601)]
    public void Should_Divide_Large_Sets_Into_Groups_Of_800(int count) {

      int[] values = Enumerable.Range(1, count).ToArray();

      var expectedGroups = new List<string>();

      for (int offset = 0; offset < count; offset += 800) {

        var group = values.Skip(offset).Take(800);

        expectedGroups.Add($"FIELD IN ({string.Join(", ", group)})");
      }

      string expected = $"({string.Join(" OR ", expectedGroups)})";

      string filter = SearchExpression.ParseInSet("FIELD", values);

      Assert.Equal(expected, filter);
    }

    #endregion Set expressions

    #region Valid field names

    [Theory]
    [InlineData("FIELD")]
    [InlineData("field")]
    [InlineData("FieldName")]
    [InlineData("FIELD_NAME")]
    [InlineData("FIELD_01")]
    [InlineData("_FIELD")]
    [InlineData("_")]
    [InlineData("A")]
    [InlineData("A1")]
    [InlineData("T.FIELD")]
    [InlineData("t.FieldName")]
    [InlineData("T1.FIELD_01")]
    [InlineData("TABLE_NAME.FIELD_NAME")]
    [InlineData("SCHEMA.TABLE.FIELD")]
    [InlineData("SCHEMA_01.TABLE_02.FIELD_03")]
    public void Should_Accept_Valid_Field_Names(string fieldName) {

      string filter = SearchExpression.ParseLike(fieldName, "ABC");

      Assert.Equal($"({fieldName} LIKE '%ABC%')", filter);
    }


    [Theory]
    [InlineData("FIELD")]
    [InlineData("FIELD_01")]
    [InlineData("T.FIELD")]
    [InlineData("SCHEMA.TABLE.FIELD")]
    public void Should_Accept_Valid_Field_Names_In_All_Methods(string fieldName) {

      foreach (var builder in GetExpressionBuilders()) {

        string filter = builder(fieldName);

        Assert.Contains(fieldName, filter);
      }
    }

    #endregion Valid field names

    #region Invalid field names

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("\t")]
    [InlineData("\r\n")]
    [InlineData(" FIELD")]
    [InlineData("FIELD ")]
    [InlineData("FIELD\n")]
    [InlineData("FIELD\r")]
    [InlineData("FIELD\t")]
    [InlineData("FIELD\0")]
    [InlineData("FIELD NAME")]
    [InlineData("FIELD\tNAME")]
    [InlineData("FIELD\nNAME")]
    [InlineData("1FIELD")]
    [InlineData("01_FIELD")]
    [InlineData(".FIELD")]
    [InlineData("FIELD.")]
    [InlineData("T..FIELD")]
    [InlineData("T. FIELD")]
    [InlineData("T .FIELD")]
    [InlineData("T.1FIELD")]
    [InlineData("FIELD-NAME")]
    [InlineData("FIELD+NAME")]
    [InlineData("FIELD=NAME")]
    [InlineData("FIELD/NAME")]
    [InlineData("FIELD\\NAME")]
    [InlineData("FIELD;")]
    [InlineData("FIELD,")]
    [InlineData("FIELD'")]
    [InlineData("FIELD\"")]
    [InlineData("FIELD--")]
    [InlineData("FIELD/*comment*/")]
    [InlineData("FIELD#")]
    [InlineData("FIELD%")]
    [InlineData("FIELD*")]
    [InlineData("FIELD?")]
    [InlineData("FIELD@")]
    [InlineData("FIELD$")]
    [InlineData("FIELD:")]
    [InlineData("FIELD{0}")]
    [InlineData("UPPER(FIELD)")]
    [InlineData("(FIELD)")]
    [InlineData("[FIELD]")]
    [InlineData("\"FIELD\"")]
    [InlineData("`FIELD`")]
    [InlineData("FIELD AS ALIAS")]
    [InlineData("FIELD DESC")]
    [InlineData("CAMPO_Á")]
    [InlineData("CAMPO_Ñ")]
    [InlineData("ＦＩＥＬＤ")]
    public void Should_Reject_Invalid_Field_Names(string fieldName) {

      Assert.Throws<AssertionFailsException>(() => SearchExpression.ParseLike(fieldName, "ABC"));
    }


    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("FIELD NAME")]
    [InlineData("FIELD--")]
    [InlineData("FIELD;")]
    [InlineData("UPPER(FIELD)")]
    [InlineData("FIELD\n")]
    public void Should_Reject_Invalid_Field_Names_In_All_Methods(string fieldName) {

      foreach (var builder in GetExpressionBuilders()) {

        Assert.Throws<AssertionFailsException>(() => builder(fieldName));
      }
    }

    #endregion Invalid field names

    #region Empty filters

    [Fact]
    public void Should_Preserve_Empty_Filter_Behavior() {

      Assert.Equal(string.Empty,
        SearchExpression.ParseLike("FIELD", string.Empty));

      Assert.Equal(string.Empty,
        SearchExpression.ParseLike("FIELD", Array.Empty<string>()));

      Assert.Equal(string.Empty,
        SearchExpression.ParseInSet("FIELD", Array.Empty<int>()));

      Assert.Equal(string.Empty,
        SearchExpression.ParseInSet("FIELD", Array.Empty<long>()));

      Assert.Equal(string.Empty,
        SearchExpression.ParseInSet("FIELD", Array.Empty<string>()));

      Assert.Equal(string.Empty,
        SearchExpression.ParseAndLike("FIELD", string.Empty));

      Assert.Equal(string.Empty,
        SearchExpression.ParseAndLikeKeywords("FIELD", string.Empty));

      Assert.Equal(string.Empty,
        SearchExpression.ParseAndLikeWithNoiseWords("FIELD", string.Empty));

      Assert.Equal(string.Empty,
        SearchExpression.ParseOrLikeKeywords("FIELD", string.Empty));
    }


    [Fact]
    public void Should_Reject_Invalid_Field_Name_Even_With_Empty_Values() {

      const string fieldName = "FIELD--";

      Assert.Throws<AssertionFailsException>(() =>
        SearchExpression.ParseLike(fieldName, string.Empty));

      Assert.Throws<AssertionFailsException>(() =>
        SearchExpression.ParseLike(fieldName, Array.Empty<string>()));

      Assert.Throws<AssertionFailsException>(() =>
        SearchExpression.ParseInSet(fieldName, Array.Empty<int>()));

      Assert.Throws<AssertionFailsException>(() =>
        SearchExpression.ParseInSet(fieldName, Array.Empty<long>()));

      Assert.Throws<AssertionFailsException>(() =>
        SearchExpression.ParseInSet(fieldName, Array.Empty<string>()));

      Assert.Throws<AssertionFailsException>(() =>
        SearchExpression.ParseAndLike(fieldName, string.Empty));

      Assert.Throws<AssertionFailsException>(() =>
        SearchExpression.ParseAndLikeKeywords(fieldName, string.Empty));

      Assert.Throws<AssertionFailsException>(() =>
        SearchExpression.ParseAndLikeWithNoiseWords(fieldName, string.Empty));

      Assert.Throws<AssertionFailsException>(() =>
        SearchExpression.ParseOrLikeKeywords(fieldName, string.Empty));
    }

    #endregion Empty filters

    #region Integer values

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(-1)]
    [InlineData(1500)]
    [InlineData(-1500)]
    [InlineData(int.MinValue)]
    [InlineData(int.MaxValue)]
    public void Should_Preserve_Integer_Values(int value) {

      string expected = value.ToString(CultureInfo.InvariantCulture);

      AssertNumericExpressions(value, expected);
    }


    [Theory]
    [InlineData(0L)]
    [InlineData(-1L)]
    [InlineData(3000000000L)]
    [InlineData(-3000000000L)]
    [InlineData(long.MinValue)]
    [InlineData(long.MaxValue)]
    public void Should_Preserve_Long_Values(long value) {

      string expected = value.ToString(CultureInfo.InvariantCulture);

      AssertNumericExpressions(value, expected);
    }


    [Fact]
    public void Should_Preserve_Other_Integral_Types() {

      AssertNumericExpressions((byte) 255, "255");
      AssertNumericExpressions((sbyte) -128, "-128");

      AssertNumericExpressions((short) -32768, "-32768");
      AssertNumericExpressions((ushort) 65535, "65535");

      AssertNumericExpressions(uint.MaxValue, "4294967295");

      AssertNumericExpressions(ulong.MaxValue,
                               "18446744073709551615");
    }

    #endregion Integer values

    #region Decimal values

    [Theory]
    [InlineData("0", "0")]
    [InlineData("1", "1")]
    [InlineData("-1", "-1")]
    [InlineData("15.75", "15.75")]
    [InlineData("-123.45", "-123.45")]
    [InlineData("0.0001", "0.0001")]
    [InlineData("-0.0001", "-0.0001")]
    [InlineData("1234567890.123456789",
                "1234567890.123456789")]
    [InlineData("79228162514264337593543950335",
                "79228162514264337593543950335")]
    [InlineData("-79228162514264337593543950335",
                "-79228162514264337593543950335")]
    public void Should_Preserve_Decimal_Values(string source,
                                               string expected) {

      decimal value = decimal.Parse(source,
                                    CultureInfo.InvariantCulture);

      AssertNumericExpressions(value, expected);
    }


    [Fact]
    public void Should_Preserve_Decimal_Scale() {

      AssertNumericExpressions(15.7500m, "15.7500");
      AssertNumericExpressions(-15.7500m, "-15.7500");
      AssertNumericExpressions(0.00m, "0.00");
    }

    #endregion Decimal values

    #region Floating point values

    [Theory]
    [InlineData(0.0f, "0")]
    [InlineData(1.0f, "1")]
    [InlineData(-1.0f, "-1")]
    [InlineData(1.25f, "1.25")]
    [InlineData(-1.25f, "-1.25")]
    [InlineData(0.125f, "0.125")]
    public void Should_Preserve_Single_Values(float value,
                                               string expected) {

      AssertNumericExpressions(value, expected);
    }


    [Theory]
    [InlineData(0.0d, "0")]
    [InlineData(1.0d, "1")]
    [InlineData(-1.0d, "-1")]
    [InlineData(15.75d, "15.75")]
    [InlineData(-15.75d, "-15.75")]
    [InlineData(0.125d, "0.125")]
    public void Should_Preserve_Double_Values(double value,
                                               string expected) {

      AssertNumericExpressions(value, expected);
    }

    #endregion Floating point values

    #region Culture independence

    [Theory]
    [InlineData("en-US")]
    [InlineData("es-MX")]
    [InlineData("de-DE")]
    [InlineData("fr-FR")]
    [InlineData("es-ES")]
    public void Should_Format_Numbers_Independently_Of_Culture(
                                      string cultureName) {

      WithCulture(new CultureInfo(cultureName), () => {

        AssertNumericExpressions(-1, "-1");
        AssertNumericExpressions(-3000000000L, "-3000000000");

        AssertNumericExpressions(1234.56m, "1234.56");
        AssertNumericExpressions(-1234.56m, "-1234.56");

        AssertNumericExpressions(15.75f, "15.75");
        AssertNumericExpressions(-15.75d, "-15.75");
      });
    }


    [Fact]
    public void Should_Ignore_Custom_Numeric_Separators_And_Signs() {

      var culture = (CultureInfo) CultureInfo.InvariantCulture.Clone();

      culture.NumberFormat.NegativeSign = "~";
      culture.NumberFormat.NumberDecimalSeparator = ",";

      WithCulture(culture, () => {

        AssertNumericExpressions(-1, "-1");
        AssertNumericExpressions(-1500L, "-1500");
        AssertNumericExpressions(-1234.56m, "-1234.56");
        AssertNumericExpressions(-15.75f, "-15.75");
        AssertNumericExpressions(-15.75d, "-15.75");
      });
    }


    [Fact]
    public void Should_Format_Integer_Sets_Independently_Of_Culture() {

      var culture = (CultureInfo) CultureInfo.InvariantCulture.Clone();

      culture.NumberFormat.NegativeSign = "~";

      WithCulture(culture, () => {

        int[] values = { -1500, -1, 0, 1, 1500 };

        string expected = "(FIELD IN (-1500, -1, 0, 1, 1500))";

        Assert.Equal(expected, SearchExpression.ParseInSet("FIELD", values));

        IEnumerable<int> enumerable = new List<int>(values);

        Assert.Equal(expected, SearchExpression.ParseInSet("FIELD", enumerable));

        Assert.Equal("(FIELD = -1)", SearchExpression.ParseInSet("FIELD", new[] { -1 }));
      });
    }


    [Fact]
    public void Should_Format_Long_Sets_Independently_Of_Culture() {

      var culture = (CultureInfo) CultureInfo.InvariantCulture.Clone();

      culture.NumberFormat.NegativeSign = "~";

      WithCulture(culture, () => {

        long[] values = { -3000000000L, -1L, 0L, 3000000000L };

        Assert.Equal("(FIELD IN (-3000000000, -1, 0, 3000000000))",
                     SearchExpression.ParseInSet("FIELD", values));

        Assert.Equal("(FIELD = -1)",
                     SearchExpression.ParseInSet("FIELD", new[] { -1L }));
      });
    }

    #endregion Culture independence

    #region Text compatibility

    [Theory]
    [InlineData("ABC", "abc")]
    [InlineData("CONTOSO", "contoso")]
    [InlineData("Información", "informacion")]
    [InlineData("Financial Services", "financial services")]
    [InlineData("ABC-123", "abc 123")]
    [InlineData("123.45", "123 45")]
    [InlineData("-1", "1")]
    public void Should_Preserve_Historical_Text_Normalization(string value, string expected) {

      Assert.Equal($"(FIELD = '{expected}')", SearchExpression.ParseEquals("FIELD", value));

      Assert.Equal($"(FIELD <> '{expected}')", SearchExpression.ParseDistinct("FIELD", value));
    }

    #endregion Text compatibility

    #region Helpers

    static private void AssertNumericExpressions(object value,
                                             string expected) {

      Assert.Equal($"(FIELD = {expected})",
        SearchExpression.ParseEquals("FIELD", value));

      Assert.Equal($"(FIELD <> {expected})",
        SearchExpression.ParseDistinct("FIELD", value));
    }


    static private void WithCulture(CultureInfo culture, Action action) {

      CultureInfo previousCulture = Thread.CurrentThread.CurrentCulture;

      try {

        Thread.CurrentThread.CurrentCulture = culture;

        action();

      } finally {

        Thread.CurrentThread.CurrentCulture = previousCulture;
      }
    }

    static private Func<string, string>[] GetExpressionBuilders() {

      return new Func<string, string>[] {

        fieldName =>
          SearchExpression.ParseLike(fieldName, "ABC"),

        fieldName =>
          SearchExpression.ParseLike(fieldName, new[] { "ABC%" }),

        fieldName =>
          SearchExpression.ParseAndLike(fieldName, "ABC XYZ"),

        fieldName =>
          SearchExpression.ParseAndLikeKeywords(fieldName, "ABC XYZ"),

        fieldName =>
          SearchExpression.ParseAndLikeWithNoiseWords(fieldName, "ABC XYZ"),

        fieldName =>
          SearchExpression.ParseOrLikeKeywords(fieldName, "ABC XYZ"),

        fieldName =>
          SearchExpression.ParseEquals(fieldName, 100),

        fieldName =>
          SearchExpression.ParseDistinct(fieldName, 100),

        fieldName =>
          SearchExpression.ParseBetweenValues(fieldName, "100", "200"),

        fieldName =>
          SearchExpression.ParseBetweenDates(fieldName,
                                             "2026/01/01",
                                             "2026/12/31"),

        fieldName =>
          SearchExpression.ParseBetweenDates(fieldName,
                                             new DateTime(2026, 1, 1),
                                             new DateTime(2026, 12, 31)),

        fieldName =>
          SearchExpression.ParseInSet(fieldName, new[] { "ABC", "XYZ" }),

        fieldName =>
          SearchExpression.ParseInSet(fieldName, new[] { 1, 2, 3 }),

        fieldName =>
          SearchExpression.ParseInSet(fieldName,
                                       new List<int> { 1, 2, 3 }),

        fieldName =>
          SearchExpression.ParseInSet(fieldName, new[] { 1L, 2L, 3L })

      };
    }

    #endregion Helpers

  } // class SearchExpressionTests

} // namespace Empiria.Tests.Data

