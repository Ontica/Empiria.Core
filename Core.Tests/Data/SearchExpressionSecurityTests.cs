/* Empiria Core  *********************************************************************************************
*                                                                                                            *
*  Module   : Empiria Core Tests                         Component : Test cases                              *
*  Assembly : Empiria.Core.Tests.dll                     Pattern   : Unit tests                              *
*  Type     : SearchExpressionSecurityTests              License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Security unit tests for SearchExpression methods.                                              *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/


using System;
using Xunit;

namespace Empiria.Tests.Data {

  /// <summary>Security unit tests for SearchExpression methods.</summary>
  public class SearchExpressionSecurityTests {

    #region Like expressions

    [Theory]
    [InlineData("O'Connor", "O''Connor")]
    [InlineData("D'Angelo", "D''Angelo")]
    [InlineData("L'Oréal", "L''Oréal")]
    [InlineData("It's ready", "It''s ready")]
    [InlineData("O'Brien & Associates", "O''Brien & Associates")]
    [InlineData("Children's services", "Children''s services")]
    [InlineData("'", "''")]
    [InlineData("''", "''''")]
    [InlineData("'ABC'", "''ABC''")]
    [InlineData("ABC'", "ABC''")]
    [InlineData("'ABC", "''ABC")]
    [InlineData("A'B'C", "A''B''C")]
    [InlineData("O'Connor 100%", "O''Connor 100%")]
    [InlineData("D'Angelo_01", "D''Angelo_01")]
    public void Should_Escape_Apostrophes_In_Like_Expression(string value, string expected) {

      string filter = SearchExpression.ParseLike("FIELD", value);

      Assert.Equal($"(FIELD LIKE '%{expected}%')", filter);
    }


    [Theory]
    [InlineData("A = B")]
    [InlineData("100 = 100")]
    [InlineData("A AND B")]
    [InlineData("A OR B")]
    [InlineData("Amount > 1000")]
    [InlineData("Amount <= 2000")]
    [InlineData("Tax = 16%")]
    [InlineData("Product (A-01)")]
    [InlineData("Product \"ABC\"")]
    [InlineData("A; B; C")]
    [InlineData("A--B")]
    [InlineData("A/*B*/C")]
    [InlineData("A_B")]
    [InlineData("A%B")]
    [InlineData("México")]
    [InlineData("Información financiera")]
    [InlineData("Reference 2026/001")]
    [InlineData("C:\\Documents\\Files")]
    [InlineData("A{0}B")]
    [InlineData("A[B]C")]
    [InlineData("A&B")]
    public void Should_Preserve_Legitimate_Text_In_Like_Expression(string value) {

      string filter = SearchExpression.ParseLike("FIELD", value);

      Assert.Equal($"(FIELD LIKE '%{value}%')", filter);
    }

    #endregion Like expressions

    #region Like pattern collections

    [Theory]
    [InlineData("O'Connor%", "O''Connor%")]
    [InlineData("%D'Angelo", "%D''Angelo")]
    [InlineData("%L'Oréal%", "%L''Oréal%")]
    [InlineData("ABC'DEF", "ABC''DEF")]
    [InlineData("A'B'C%", "A''B''C%")]
    [InlineData("'", "''")]
    [InlineData("''", "''''")]
    public void Should_Escape_Apostrophes_In_Like_Pattern(string value, string expected) {

      string filter = SearchExpression.ParseLike("FIELD", new[] { value });

      Assert.Equal($"(FIELD LIKE '{expected}')", filter);
    }


    [Fact]
    public void Should_Escape_Each_Like_Pattern_Independently() {

      string[] values = { "O'Connor%", "%D'Angelo", "%ABC%", "XYZ" };

      string filter = SearchExpression.ParseLike("FIELD", values);

      Assert.Equal("(FIELD LIKE 'O''Connor%' OR " +
                   "FIELD LIKE '%D''Angelo' OR " +
                    "FIELD LIKE '%ABC%' OR " +
                    "FIELD LIKE 'XYZ')", filter);
    }


    [Fact]
    public void Should_Ignore_Empty_Patterns_And_Escape_Valid_Ones() {

      string[] values = { "", " ", "O'Connor%", "", "ABC%" };

      string filter = SearchExpression.ParseLike("FIELD", values);

      Assert.Equal("(FIELD LIKE 'O''Connor%' OR FIELD LIKE 'ABC%')", filter);
    }


    [Fact]
    public void Should_Trim_Patterns_Before_Escaping_Them() {

      string[] values = { "  O'Connor%  ", "  ABC%  " };

      string filter = SearchExpression.ParseLike("FIELD", values);

      Assert.Equal("(FIELD LIKE 'O''Connor%' OR FIELD LIKE 'ABC%')", filter);
    }

    #endregion Like pattern collections

    #region Text set expressions

    [Theory]
    [InlineData("O'Connor", "O''Connor")]
    [InlineData("D'Angelo", "D''Angelo")]
    [InlineData("L'Oréal", "L''Oréal")]
    [InlineData("It's ready", "It''s ready")]
    [InlineData("'", "''")]
    [InlineData("''", "''''")]
    [InlineData("'ABC'", "''ABC''")]
    [InlineData("A'B'C", "A''B''C")]
    public void Should_Escape_Apostrophes_In_Single_Text_Set(string value, string expected) {

      string filter = SearchExpression.ParseInSet("FIELD", new[] { value });

      Assert.Equal($"(FIELD = '{expected}')", filter);
    }


    [Fact]
    public void Should_Escape_Each_Text_Set_Value_Independently() {

      string[] values = { "O'Connor", "D'Angelo", "ABC", "L'Oréal" };

      string filter = SearchExpression.ParseInSet("FIELD", values);

      Assert.Equal("(FIELD IN ('O''Connor', 'D''Angelo', " +
                   "'ABC', 'L''Oréal'))", filter);
    }


    [Fact]
    public void Should_Trim_Text_Set_Values_Before_Escaping_Them() {

      string[] values = { "  O'Connor  ", "  ABC  " };

      string filter = SearchExpression.ParseInSet("FIELD", values);

      Assert.Equal("(FIELD IN ('O''Connor', 'ABC'))", filter);
    }


    [Theory]
    [InlineData("100%")]
    [InlineData("A_B")]
    [InlineData("A = B")]
    [InlineData("A OR B")]
    [InlineData("A--B")]
    [InlineData("A/*B*/C")]
    [InlineData("A;B")]
    [InlineData("A\"B")]
    [InlineData("A{0}B")]
    [InlineData("México")]
    [InlineData("2026/001")]
    public void Should_Preserve_Legitimate_Text_In_Set(string value) {

      string filter = SearchExpression.ParseInSet("FIELD", new[] { value });

      Assert.Equal($"(FIELD = '{value}')", filter);
    }

    #endregion Text set expressions


    #region Unsupported values

    [Theory]
    [InlineData(float.NaN)]
    [InlineData(float.PositiveInfinity)]
    [InlineData(float.NegativeInfinity)]
    public void Should_Reject_Non_Finite_Single_Values(float value) {

      Assert.Throws<AssertionFailsException>(() =>
        SearchExpression.ParseEquals("FIELD", value));

      Assert.Throws<AssertionFailsException>(() =>
        SearchExpression.ParseDistinct("FIELD", value));
    }


    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void Should_Reject_Non_Finite_Double_Values(double value) {

      Assert.Throws<AssertionFailsException>(() =>
        SearchExpression.ParseEquals("FIELD", value));

      Assert.Throws<AssertionFailsException>(() =>
        SearchExpression.ParseDistinct("FIELD", value));
    }


    [Fact]
    public void Should_Reject_Null_Values() {

      Assert.Throws<AssertionFailsException>(() =>
        SearchExpression.ParseEquals("FIELD", null));

      Assert.Throws<AssertionFailsException>(() =>
        SearchExpression.ParseDistinct("FIELD", null));
    }


    [Fact]
    public void Should_Reject_DBNull_Values() {

      Assert.Throws<AssertionFailsException>(() =>
        SearchExpression.ParseEquals("FIELD", DBNull.Value));

      Assert.Throws<AssertionFailsException>(() =>
        SearchExpression.ParseDistinct("FIELD", DBNull.Value));
    }


    [Fact]
    public void Should_Reject_Unsupported_Object_Types() {

      object[] values = {
                      new object(),
                      new int[] { 1, 2, 3 },
                      new string[] { "ABC", "XYZ" },
                      new TimeSpan(1, 30, 0),
                      Guid.Empty,
                      'A'
                    };

      foreach (object value in values) {

        Assert.Throws<AssertionFailsException>(() =>
          SearchExpression.ParseEquals("FIELD", value));

        Assert.Throws<AssertionFailsException>(() =>
          SearchExpression.ParseDistinct("FIELD", value));
      }
    }


    [Fact]
    public void Should_Not_Use_Arbitrary_Object_String_Representation() {

      var value = new UnsupportedSearchValue();

      Assert.Throws<AssertionFailsException>(() =>
        SearchExpression.ParseEquals("FIELD", value));

      Assert.Throws<AssertionFailsException>(() =>
        SearchExpression.ParseDistinct("FIELD", value));
    }


    private sealed class UnsupportedSearchValue {

      public override string ToString() {

        throw new InvalidOperationException(
          "Unsupported values should not be converted to text.");
      }
    }

    #endregion Unsupported values


  } // class SearchExpressionSecurityTests

} // namespace Empiria.Tests.Data
