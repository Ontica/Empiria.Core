/* Empiria Core **********************************************************************************************
*                                                                                                            *
*  Module   : Empiria Strings                            Component : Services Layer                          *
*  Assembly : Empiria.Core.dll                           Pattern   : Static methods library                  *
*  Type     : EmpiriaString (partial)                    License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Static partial class with methods for string security.                                         *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/

using System;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

using Empiria.Security;

namespace Empiria {

  /// <summary>Static partial class with methods for string security.</summary>
  static public partial class EmpiriaString {

    #region Fields

    static private readonly string[] _unsafePatterns = {
        @"(""|\s|^)select\s+.+\s+from\s",
        @"(""|\s|^)insert\s+into\s",
        @"(""|\s|^)update\s+.+\s+set\s",
        @"(""|\s|^)delete\s+from\s",
        @"(""|\s|^)(drop|create|alter)\s+" +
          @"(table|database|schema|view|index|procedure|proc|package|function|" +
          @"trigger|sequence|synonym|user|login|role|column|constraint|" +
          @"type|default|rule|assembly|certificate|credential|queue|service|" +
          @"statistics|tablespace|profile|cluster|context|directory|" +
          @"materialized\s+view|package\s+body|partition\s+function|" +
          @"fulltext\s+index|database\s+link)\s",
        @"(""|\s|^)truncate\s+table\s",
        @"'\s+(AND|OR)\s+[0-9]+\s*(=|<>|!=|<=|>=|<|>)\s*[0-9]+\b",
        @"'\s+(AND|OR)\s+'[^'\r\n]*'\s*(=|<>|!=|<=|>=|<|>)\s*'[^'\r\n]*'",
        @"\bunion\s+(all\s+|distinct\s+)?select\b",
        @"\b(grant|revoke)\s+.+\s+(to|from)\s+",
        @"\bexecute\s+immediate\b",
        @"\b(dbms_sql|dbms_lock|dbms_scheduler|dbms_pipe)\s*\.",
        @"\b(utl_http|utl_tcp|utl_file|utl_inaddr)\s*\.",
        @"(""|\s|^)exec(ute)?\s+\S",
        @"(""|\s|^)(sysadmin|is_member|is_srvrolemember)",
        @"(""|\s|^)(sys\.)\w",
        @"(""|\s|^)(xp|sp|apd|do|qry|write|user|all|db)_\w",
        @"\bjavascript\s*:",
        @"\bvbscript\s*:",
        @"\bdata\s*:\s*text/html\b",
        @"\bdata\s*:\s*application/xhtml\+xml\b",
        @"<\s*script\b", @"<\s*/\s*script\s*>",
        @"<\s*iframe\b", @"<\s*/\s*iframe\s*>",
        @"<\s*object\b", @"<\s*/\s*object\s*>",
        @"<\s*embed\b", @"<\s*applet\b", @"<\s*/\s*applet\s*>",
        @"<\s*meta\b", @"<\s*base\b",
        @"<\s*style\b", @"<\s*/\s*style\s*>",
        @"<\s*svg\b", @"<\s*/\s*svg\s*>", @"<\s*img\b",
        @"<\s*html\b", @"<\s*/\s*html\s*>", @"<\s*head\b", @"<\s*/\s*head\s*>",
        @"<\s*body\b", @"<\s*/\s*body\s*>",
        @"<\s*form\b", @"<\s*/\s*form\s*>", @"<\s*input\b",
        @"<\s*a\b", @"<\s*/\s*a\s*>", @"<\s*link\b", @"<\s*/\s*link\s*>",
        @"<\s*button\b", @"<\s*/\s*button\s*>",
        @"<\s*video\b", @"<\s*audio\b", @"<\s*source\b",
        @"\bfunction\s*\(", @"\bsub\s*\(", @"\balert\s*\(", @"\bhref\s*=",
        @"\bexpression\s*\(", @"\bbenchmark\s*\(", @"\bsleep\s*\(",
        @"\bwaitfor\s+delay\b",
        @"\b(onload|onerror|onclick|ondblclick|" +
          @"onmouseover|onmouseout|onmouseenter|onmouseleave|" +
          @"onmousemove|onmousedown|onmouseup|" +
          @"onkeydown|onkeyup|onkeypress|" +
          @"onfocus|onblur|onchange|oninput|onsubmit|onreset|" +
          @"onscroll|onresize|onwheel|" +
          @"ontouchstart|ontouchend|ontouchmove|" +
          @"onanimationstart|onanimationend|onanimationiteration|" +
          @"ontransitionend|onpointerdown|onpointerup|" +
          @"onpointermove|oncontextmenu)\s*=",
    };


    static private readonly Regex[] _unsafeRegexPatterns =
                    _unsafePatterns.Select(pattern => new Regex(pattern,
                                                                RegexOptions.IgnoreCase | RegexOptions.CultureInvariant,
                                                                TimeSpan.FromMilliseconds(200)))
                                   .ToArray();

    #endregion Fields

    #region Methods

    static public void EnsureIsSafe(string value, string message) {
      if (IsSafe(value)) {
        return;
      }

      EmpiriaLog.Critical(message);

      throw new SecurityException(SecurityException.Msg.UnsafeInput);
    }


    static public bool IsSafe(string source) {
      return !IsUnsafe(source);
    }


    static public bool IsUnsafe(string source) {
      if (string.IsNullOrWhiteSpace(source)) {
        return false;
      }

      try {
        string normalized = source.Normalize(NormalizationForm.FormC);

        return _unsafeRegexPatterns.Any(regex => regex.IsMatch(normalized));

      } catch (RegexMatchTimeoutException) {
        return true;

      } catch (ArgumentException) {
        return true;
      }
    }

    #endregion Methods

  }  // class EmpiriaString

} // namespace Empiria
