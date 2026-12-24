namespace YIUIFramework
{
	public static class NumChecker
	{
		public static bool CheckRange(ref float value, float min, float max)
		{
			if (WrappersManagerImpl.IsPatched(2476))
			{
				return WrappersManagerImpl.GetPatch(2476).__Gen_Wrap_467(ref value, min, max);
			}
			if (value < min)
			{
				value = min;
				return false;
			}
			if (value > max)
			{
				value = max;
				return false;
			}
			return true;
		}

		public static float GetRange(float value, float min, float max)
		{
			if (WrappersManagerImpl.IsPatched(2477))
			{
				return WrappersManagerImpl.GetPatch(2477).__Gen_Wrap_461(value, min, max);
			}
			CheckRange(ref value, min, max);
			return value;
		}
	}
}
