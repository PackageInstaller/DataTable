namespace FrameSync.Extension
{
	public static class StringExtensions
	{
		public static int ToInt(this string target, int defaultValue = 0)
		{
			int.TryParse(target, out defaultValue);
			return defaultValue;
		}

		public static uint ToUInt(this string target, uint defaultValue = 0u)
		{
			uint.TryParse(target, out defaultValue);
			return defaultValue;
		}

		public static long ToLong(this string target, long defaultValue = 0L)
		{
			long.TryParse(target, out defaultValue);
			return defaultValue;
		}

		public static ulong ToULong(this string target, ulong defaultValue = 0uL)
		{
			ulong.TryParse(target, out defaultValue);
			return defaultValue;
		}

		public static double ToDouble(this string target, double defaultValue = 0.0)
		{
			double.TryParse(target, out defaultValue);
			return defaultValue;
		}

		public static float ToFloat(this string target, float defaultValue = 0f)
		{
			float.TryParse(target, out defaultValue);
			return defaultValue;
		}
	}
}
