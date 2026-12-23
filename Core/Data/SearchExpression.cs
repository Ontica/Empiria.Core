/* Empiria Core  *********************************************************************************************
*                                                                                                            *
*  Module   : Data processing services                     Component : Searching and filtering               *
*  Assembly : Empiria.Core.dll                             Pattern   : Utility class                         *
*  Type     : SearchExpression                             License   : Please read LICENSE.txt file          *
*                                                                                                            *
*  Summary  : Contains methods to build search expressions.                                                  *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace Empiria {

  /// <summary>Contains methods to build search expressions.</summary>
  static public class SearchExpression {

    #region Fields

    static readonly private Regex _fieldNameRegex =
      new Regex(@"\A[A-Za-z_][A-Za-z0-9_]*(\.[A-Za-z_][A-Za-z0-9_]*)*\z",
                RegexOptions.CultureInvariant,
                TimeSpan.FromMilliseconds(100));

    #endregion Fields

    #region Properties

    static public string AllRecordsFilter {
      get {
        return "(1 = 1)";
      }
    }

    static public string NoRecordsFilter {
      get {
        return "(1 = 0)";
      }
    }

    #endregion Properties

    #region Methods

    static public string ParseAndLike(string fieldName, string keywords) {
      return ParseLikeExpressionUtility(fieldName, keywords, "AND", true);
    }


    static public string ParseAndLikeKeywords(string fieldName, string rawtext) {
      var keywords = EmpiriaString.BuildKeywords(rawtext);

      return ParseLikeExpressionUtility(fieldName, keywords, "AND", true);
    }


    static public string ParseAndLikeWithNoiseWords(string fieldName, string keywords) {
      return ParseLikeExpressionUtility(fieldName, keywords, "AND", false);
    }


    static public string ParseBetweenDates(string fieldName, DateTime fromDate, DateTime toDate) {
      return ParseBetweenDates(fieldName, fromDate.ToShortDateString(), toDate.ToShortDateString());
    }


    static public string ParseBetweenDates(string fieldName, string fromDate, string toDate) {

      AssertValidFieldName(fieldName);

      string dateWithTime1 = fromDate.CompareTo(toDate) <= 0 ?
                                  Format(fromDate + " 00:00:00") : Format(toDate + " 00:00:00");
      string dateWithTime2 = fromDate.CompareTo(toDate) <= 0 ?
                                  Format(toDate + " 23:59:59") : Format(fromDate + " 23:59:59");

      return ParseBetweenValues(fieldName, dateWithTime1, dateWithTime2);
    }


    static public string ParseBetweenValues(string fieldName, string value1, string value2) {

      AssertValidFieldName(fieldName);

      return $"(({Format(value1)} <= {fieldName}) AND ({fieldName} <= {Format(value2)}))";
    }


    static public string ParseDistinct(string fieldName, object fieldValue) {

      AssertValidFieldName(fieldName);

      return $"({fieldName} <> {Format(fieldValue)})";
    }


    static public string ParseEquals(string fieldName, object fieldValue) {

      AssertValidFieldName(fieldName);

      return $"({fieldName} = {Format(fieldValue)})";
    }


    static public string ParseInSet(string fieldName, IEnumerable<string> fieldValues) {

      string[] formattedValues = fieldValues.Select(x => $"'{EscapeSqlLiteral(EmpiriaString.TrimAll(x))}'")
                                            .ToArray();

      return ParseInSetUtility(fieldName, formattedValues);
    }


    static public string ParseInSet(string fieldName, int[] fieldValues) {

      string[] formattedValues = fieldValues.Select(x => x.ToString(CultureInfo.InvariantCulture))
                                            .ToArray();

      return ParseInSetUtility(fieldName, formattedValues);
    }


    static public string ParseInSet(string fieldName, IEnumerable<int> fieldValues) {

      string[] formattedValues = fieldValues.Select(x => x.ToString(CultureInfo.InvariantCulture))
                                            .ToArray();

      return ParseInSetUtility(fieldName, formattedValues);
    }


    static public string ParseInSet(string fieldName,
                                    IEnumerable<long> fieldValues) {

      string[] formattedValues = fieldValues.Select(x => x.ToString(CultureInfo.InvariantCulture))
                                            .ToArray();

      return ParseInSetUtility(fieldName, formattedValues);
    }


    static public string ParseLike(string fieldName, string fieldValue) {

      AssertValidFieldName(fieldName);

      if (EmpiriaString.IsEmpty(fieldValue)) {
        return string.Empty;
      }

      return $"({fieldName} LIKE '%{EscapeSqlLiteral(fieldValue)}%')";
    }


    static public string ParseLike(string fieldName, IEnumerable<string> values) {

      AssertValidFieldName(fieldName);

      values = values.Select(x => EmpiriaString.TrimAll(x))
                     .Where(x => x.Length != 0);

      if (values.Count() == 0) {
        return string.Empty;
      }

      var filter = new Filter();

      foreach (string value in values) {

        var temp = $"{fieldName} LIKE '{EscapeSqlLiteral(value)}'";

        filter.AppendOr(temp);
      }

      return $"({filter.ToString()})";
    }


    static public string ParseOrLikeKeywords(string fieldName, string rawtext) {

      var keywords = EmpiriaString.BuildKeywords(rawtext);

      return ParseLikeExpressionUtility(fieldName, keywords, "OR", true);
    }

    #endregion Methods

    #region Helpers

    static private void AssertValidFieldName(string fieldName) {
      Assertion.Require(fieldName, nameof(fieldName));

      bool isValid;

      try {
        isValid = _fieldNameRegex.IsMatch(fieldName);
      } catch (RegexMatchTimeoutException) {
        isValid = false;
      }

      Assertion.Require(isValid, "Invalid search expression field name.");
    }


    static private void AssertValidNumericValue(object value) {

      if (value is double doubleValue) {

        Assertion.Require(!double.IsNaN(doubleValue) &&
                          !double.IsInfinity(doubleValue), "Invalid numeric search expression value.");

      } else if (value is float floatValue) {

        Assertion.Require(!float.IsNaN(floatValue) &&
                          !float.IsInfinity(floatValue), "Invalid numeric search expression value.");
      }
    }


    static private string EscapeSqlLiteral(string value) {
      return value.Replace("'", "''");
    }


    static private string Format(object fieldValue) {

      Assertion.Require(fieldValue, nameof(fieldValue));

      Type fieldType = fieldValue.GetType();

      if (fieldType == typeof(string)) {
        return $"'{EscapeSqlLiteral(Prepare((string) fieldValue))}'";

      } else if (fieldType == typeof(DateTime)) {
        return $"#{fieldValue}#";

      } else if (IsNumericType(fieldType)) {

        AssertValidNumericValue(fieldValue);

        return Convert.ToString(fieldValue,
                                CultureInfo.InvariantCulture);

      } else if (fieldType == typeof(bool) || fieldType.IsEnum) {
        return Prepare(fieldValue.ToString());

      } else {
        Assertion.Require(false,
                          "Unsupported search expression value type.");

        return string.Empty;
      }
    }


    static private bool IsNumericType(Type type) {

      if (type.IsEnum) {
        return false;
      }

      switch (Type.GetTypeCode(type)) {

        case TypeCode.Byte:
        case TypeCode.SByte:
        case TypeCode.Int16:
        case TypeCode.UInt16:
        case TypeCode.Int32:
        case TypeCode.UInt32:
        case TypeCode.Int64:
        case TypeCode.UInt64:
        case TypeCode.Decimal:
        case TypeCode.Single:
        case TypeCode.Double:
          return true;

        default:
          return false;
      }
    }

    static private string Prepare(string fieldValue) {
      return EmpiriaString.BuildKeywords(fieldValue);
    }


    static private string ParseInSetUtility(string fieldName, string[] fieldValues) {

      AssertValidFieldName(fieldName);

      if ((fieldValues == null) || (fieldValues.Length == 0)) {
        return string.Empty;
      }

      if (fieldValues.Length == 1) {
        return $"({fieldName} = {fieldValues[0]})";
      }

      int counter = 0;
      int offset = 800;
      var sql = "";

      while (true) {
        var takedValues = fieldValues.Skip(counter).Take(offset);

        if (takedValues.Count() == 0) {
          break;
        }
        if (sql.Length > 0) {
          sql += " OR ";
        }
        sql += $"{fieldName} IN ({string.Join(", ", takedValues)})";

        counter += takedValues.Count();
      }

      return $"({sql})";
    }


    static private string ParseLikeExpressionUtility(string fieldName, string keywords,
                                                     string logicalOperator, bool removeNoiseWords) {

      AssertValidFieldName(fieldName);

      if (EmpiriaString.IsEmpty(keywords)) {
        return string.Empty;
      }

      string[] fieldValues = EmpiriaString.BuildKeywords(keywords, removeNoiseWords).Split(' ');

      string temp = string.Empty;

      for (int i = 0; i < fieldValues.Length; i++) {
        if (temp.Length != 0) {
          temp += $" {logicalOperator} ";
        }
        temp += ParseLike(fieldName, fieldValues[i]);
      }

      if (temp.Length != 0) {
        return "(" + temp + ")";
      } else {
        return string.Empty;
      }
    }

    #endregion Helpers

  } // struct SearchExpression

} // namespace Empiria
