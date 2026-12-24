namespace FrameSync.Utils
{
	public static class StringUtils
	{
		private static StringBuilder ms_temp = new StringBuilder();

		public static string ToString(Array target)
		{
			ms_temp.Length = 0;
			ms_temp.Append("[");
			if (target.Length > 0)
			{
				ms_temp.Append(target.GetValue(0));
			}
			for (int i = 1; i < target.Length; i++)
			{
				ms_temp.Append(",");
				ms_temp.Append(target.GetValue(i));
			}
			ms_temp.Append("]");
			return ms_temp.ToString();
		}

		public static string ToString(IList target)
		{
			ms_temp.Length = 0;
			ms_temp.Append("[");
			if (target.Count > 0)
			{
				ms_temp.Append(target[0]);
			}
			for (int i = 1; i < target.Count; i++)
			{
				ms_temp.Append(",");
				ms_temp.Append(target[i]);
			}
			ms_temp.Append("]");
			return ms_temp.ToString();
		}
	}
}
