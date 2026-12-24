namespace Exceptionless.Extensions
{
	public static class StringExtensions
	{
		internal static string ToLowerUnderscoredWords(this string value)
		{
			StringBuilder stringBuilder = new StringBuilder(value.Length + 10);
			for (int i = 0; i < value.Length; i++)
			{
				char c = value[i];
				if (char.IsUpper(c))
				{
					if (i > 0 && value[i - 1] != '_')
					{
						stringBuilder.Append('_');
					}
					stringBuilder.Append(char.ToLower(c));
				}
				else
				{
					stringBuilder.Append(c);
				}
			}
			return stringBuilder.ToString();
		}

		public static bool AnyWildcardMatches(this string value, IEnumerable<string> patternsToMatch, bool ignoreCase = true)
		{
			if (patternsToMatch == null || value == null)
			{
				return false;
			}
			return patternsToMatch.Any((string pattern) => value.IsPatternMatch(pattern, ignoreCase));
		}

		internal static bool IsPatternMatch(this string value, string pattern, bool ignoreCase = true)
		{
			if (pattern == null)
			{
				return value == null;
			}
			if (pattern.Equals("*"))
			{
				return true;
			}
			if (value == null)
			{
				return false;
			}
			bool flag = pattern.StartsWith("*");
			if (flag)
			{
				pattern = pattern.Substring(1);
			}
			bool flag2 = pattern.EndsWith("*");
			if (flag2)
			{
				pattern = pattern.Substring(0, pattern.Length - 1);
			}
			StringComparison comparisonType = (ignoreCase ? StringComparison.InvariantCultureIgnoreCase : StringComparison.InvariantCulture);
			if (flag & flag2)
			{
				return value.IndexOf(pattern ?? "", comparisonType) >= 0;
			}
			if (flag)
			{
				return value.EndsWith(pattern, comparisonType);
			}
			if (flag2)
			{
				return value.StartsWith(pattern, comparisonType);
			}
			return string.Equals(value, pattern, comparisonType);
		}

		internal static string[] SplitAndTrim(this string input, params char[] separator)
		{
			if (string.IsNullOrEmpty(input))
			{
				return new string[0];
			}
			string[] array = input.Split(separator, StringSplitOptions.RemoveEmptyEntries);
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = array[i].Trim();
			}
			return array;
		}

		internal static bool ToBoolean(this string input, bool @default = false)
		{
			if (string.IsNullOrEmpty(input))
			{
				return @default;
			}
			input = input.ToLowerInvariant().Trim();
			if (bool.TryParse(input, out var result))
			{
				return result;
			}
			if (string.Equals(input, "yes") || string.Equals(input, "1"))
			{
				return true;
			}
			if (string.Equals(input, "no") || string.Equals(input, "0"))
			{
				return false;
			}
			return @default;
		}

		internal static string ToHex(this IEnumerable<byte> bytes)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (byte @byte in bytes)
			{
				stringBuilder.Append(@byte.ToString("x2"));
			}
			return stringBuilder.ToString();
		}

		internal static bool IsValidIdentifier(this string value)
		{
			if (value == null)
			{
				return false;
			}
			for (int i = 0; i < value.Length; i++)
			{
				if (!char.IsLetterOrDigit(value[i]) && value[i] != '-')
				{
					return false;
				}
			}
			return true;
		}
	}
}
