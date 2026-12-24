namespace YIUIFramework
{
	public static class RectExtensions
	{
		private static Regex parseRegex;

		public static Rect Parse(string text)
		{
			if (WrappersManagerImpl.IsPatched(2377))
			{
				return WrappersManagerImpl.GetPatch(2377).__Gen_Wrap_429(text);
			}
			if (!TryParse(text, out var rect))
			{
				throw new FormatException($"The string {text} can not convert to Rect.");
			}
			return rect;
		}

		public static bool TryParse(string text, out Rect rect)
		{
			if (WrappersManagerImpl.IsPatched(2378))
			{
				return WrappersManagerImpl.GetPatch(2378).__Gen_Wrap_428(text, out rect);
			}
			if (parseRegex == null)
			{
				parseRegex = new Regex("^\\(x:(.*), y:(.*), width:(.*), height:(.*)\\)$");
			}
			Match match = parseRegex.Match(text);
			if (!match.Success || match.Groups.Count != 5)
			{
				rect = Rect.zero;
				return false;
			}
			if (!float.TryParse(match.Groups[1].Value, out var result))
			{
				rect = Rect.zero;
				return false;
			}
			if (!float.TryParse(match.Groups[2].Value, out var result2))
			{
				rect = Rect.zero;
				return false;
			}
			if (!float.TryParse(match.Groups[3].Value, out var result3))
			{
				rect = Rect.zero;
				return false;
			}
			if (!float.TryParse(match.Groups[4].Value, out var result4))
			{
				rect = Rect.zero;
				return false;
			}
			rect = new Rect(result, result2, result3, result4);
			return true;
		}
	}
}
