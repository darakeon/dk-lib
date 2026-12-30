using System;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Keon.Eml
{
	/// <summary>
	/// QuotedPrintable Helper
	/// </summary>
	public static class QuotedPrintable
	{
		/// <summary>
		/// Decode quoted-printable text into human readable text
		/// </summary>
		/// <param name="text">Text in quoted-printable format</param>
		/// <returns>Decoded text</returns>
		public static String FromQuotedPrintable(this String text)
		{
			text = text.Replace("\"\"", "\"");
			text = Regex.Replace(text, "=\r?\n", "");

			return Regex.Replace(text, "(?:=[0-9A-Fa-f]{2})+", match =>
			{
				var bytes = match.Value
					.Split(new[] { '=' }, StringSplitOptions.RemoveEmptyEntries)
					.Select(hex => Convert.ToByte(hex, 16))
					.ToArray();
				return Encoding.UTF8.GetString(bytes);
			});
		}

		/// <summary>
		/// Decode quoted-printable lines into human readable text
		/// </summary>
		/// <param name="lines">Text in quoted-printable format</param>
		/// <returns>Decoded text</returns>
		public static String[] FromQuotedPrintable(this String[] lines)
		{
			return String.Join("\n", lines)
				.FromQuotedPrintable()
				.Split("\n");
		}
	}
}
