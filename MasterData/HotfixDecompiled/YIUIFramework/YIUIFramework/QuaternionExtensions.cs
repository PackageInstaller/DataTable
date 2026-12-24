namespace YIUIFramework
{
	public static class QuaternionExtensions
	{
		public static Quaternion Parse(string text)
		{
			if (WrappersManagerImpl.IsPatched(2376))
			{
				return WrappersManagerImpl.GetPatch(2376).__Gen_Wrap_427(text);
			}
			string[] array = text.Substring(1, text.Length - 2).Split(',');
			float x = float.Parse(array[0]);
			float y = float.Parse(array[1]);
			float z = float.Parse(array[2]);
			float w = float.Parse(array[3]);
			return new Quaternion(x, y, z, w);
		}
	}
}
