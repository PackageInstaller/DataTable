namespace YIUIFramework
{
	public static class Vector3Extensions
	{
		public static Vector3 Parse(string text)
		{
			if (WrappersManagerImpl.IsPatched(2406))
			{
				return WrappersManagerImpl.GetPatch(2406).__Gen_Wrap_430(text);
			}
			if (!TryParse(text, out var v))
			{
				throw new FormatException($"The string {text} can not convert to Rect.");
			}
			return v;
		}

		public static bool TryParse(string text, out Vector3 v)
		{
			if (WrappersManagerImpl.IsPatched(2407))
			{
				return WrappersManagerImpl.GetPatch(2407).__Gen_Wrap_448(text, out v);
			}
			if (text.Length < 2 || text[0] != '(' || text[text.Length - 1] != ')')
			{
				v = Vector3.zero;
				return false;
			}
			string[] array = text.Substring(1, text.Length - 2).Split(',');
			if (array.Length != 3)
			{
				v = Vector3.zero;
				return false;
			}
			float x = float.Parse(array[0]);
			float y = float.Parse(array[1]);
			float z = float.Parse(array[2]);
			v = new Vector3(x, y, z);
			return true;
		}
	}
}
