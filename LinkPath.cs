/*
  File: LinkPath.cs
  Description: A relative path written as a link, readable as the file's own name
  Author: 5garashi.com Design Office
  Created: 2026-11-30
  License: MIT
  SPDX-License-Identifier: MIT
*/
using System.Globalization;
using System.Text;

namespace MdEditor;

// How mdEditor writes a link to a file beside the document (name_files/image1.png):
// the names as they are, Japanese and Chinese included, as VS Code writes a pasted or
// dropped file (markdown-language-features 10.0.0). Only what would end the link or
// change what it means is written as %XX: spaces and other blank or invisible
// characters, % (read back as %XX), # and ? (read as the part after the file), &
// (read as &amp; and the like), quotes, < >, and parentheses. VS Code puts a path with
// a space in <...>, but mdEditor writes the same path in HTML too (src="..." for a
// sized picture, and on the way from Word or a web page), where <...> is not a link;
// %20 works in both. Links already written with %XX are read as before.
internal static class LinkPath
{
    // One part of a path (a file or folder name), never containing "/".
    public static string Part(string name)
    {
        var text = new StringBuilder(name.Length);
        foreach (var rune in name.EnumerateRunes())
        {
            if (NeedsEscape(rune))
            {
                foreach (var b in Encoding.UTF8.GetBytes(rune.ToString()))
                {
                    text.Append('%').Append(b.ToString("X2", CultureInfo.InvariantCulture));
                }
            }
            else
            {
                text.Append(rune.ToString());
            }
        }

        return text.ToString();
    }

    // A relative path (with \ or /) as a link: each part as Part, joined by "/".
    public static string Of(string relative) =>
        string.Join("/", relative.Split('/', '\\').Select(Part));

    private static bool NeedsEscape(Rune rune)
    {
        if (rune.Value < 0x80)
        {
            return rune.Value <= 0x20 || rune.Value == 0x7F || "%#?&\"'<>()\\`".Contains((char)rune.Value);
        }

        return Rune.IsWhiteSpace(rune) || Rune.GetUnicodeCategory(rune) is UnicodeCategory.Control or UnicodeCategory.Format
            or UnicodeCategory.LineSeparator or UnicodeCategory.ParagraphSeparator or UnicodeCategory.PrivateUse
            or UnicodeCategory.OtherNotAssigned or UnicodeCategory.Surrogate;
    }
}
