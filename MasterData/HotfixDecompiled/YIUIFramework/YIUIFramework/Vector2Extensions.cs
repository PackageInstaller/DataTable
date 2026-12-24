namespace YIUIFramework
{
	public static class Vector2Extensions
	{
		public static Vector2 Parse(string text)
		{
			if (WrappersManagerImpl.IsPatched(2404))
			{
				return WrappersManagerImpl.GetPatch(2404).__Gen_Wrap_17(text);
			}
			if (!TryParse(text, out var v))
			{
				throw new FormatException($"The string {text} can not convert to Rect.");
			}
			return v;
		}

		public static bool TryParse(string text, out Vector2 v)
		{
			if (WrappersManagerImpl.IsPatched(2405))
			{
				return WrappersManagerImpl.GetPatch(2405).__Gen_Wrap_447(text, out v);
			}
			if (text.Length < 2 || text[0] != '(' || text[text.Length - 1] != ')')
			{
				v = Vector2.zero;
				return false;
			}
			string[] array = text.Substring(1, text.Length - 2).Split(',');
			if (array.Length != 2)
			{
				v = Vector2.zero;
				return false;
			}
			float x = float.Parse(array[0]);
			float y = float.Parse(array[1]);
			v = new Vector2(x, y);
			return true;
		}
	}
}
