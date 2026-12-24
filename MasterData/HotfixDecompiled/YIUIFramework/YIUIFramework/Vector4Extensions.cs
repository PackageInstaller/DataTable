namespace YIUIFramework
{
	public static class Vector4Extensions
	{
		public static Vector4 Parse(string text)
		{
			if (WrappersManagerImpl.IsPatched(2408))
			{
				return WrappersManagerImpl.GetPatch(2408).__Gen_Wrap_450(text);
			}
			if (!TryParse(text, out var v))
			{
				throw new FormatException($"The string {text} can not convert to Rect.");
			}
			return v;
		}

		public static bool TryParse(string text, out Vector4 v)
		{
			if (WrappersManagerImpl.IsPatched(2409))
			{
				return WrappersManagerImpl.GetPatch(2409).__Gen_Wrap_449(text, out v);
			}
			if (text.Length < 2 || text[0] != '(' || text[text.Length - 1] != ')')
			{
				v = Vector4.zero;
				return false;
			}
			string[] array = text.Substring(1, text.Length - 2).Split(',');
			if (array.Length != 4)
			{
				v = Vector4.zero;
				return false;
			}
			float x = float.Parse(array[0]);
			float y = float.Parse(array[1]);
			float z = float.Parse(array[2]);
			float w = float.Parse(array[3]);
			v = new Vector4(x, y, z, w);
			return true;
		}
	}
}
