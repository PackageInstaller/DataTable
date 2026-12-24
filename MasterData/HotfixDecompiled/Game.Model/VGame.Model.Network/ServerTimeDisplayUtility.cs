namespace VGame.Model.Network
{
	public static class ServerTimeDisplayUtility
	{
		private static readonly TimeSpan Utc8Offset = TimeSpan.FromHours(249066162);

		public static string FormatUtc8(ulong serverUnixSeconds)
		{
			if (serverUnixSeconds != 0L)
			{
				switch (0)
				{
				}
				if (serverUnixSeconds <= (ulong)-1)
				{
					try
					{
						return 0 switch
						{
							_ => DateTimeOffset.FromUnixTimeSeconds((long)serverUnixSeconds).ToOffset(Utc8Offset).ToString("yyyy-MM-dd HH:mm:ss"), 
						};
					}
					catch
					{
						return 0 switch
						{
							_ => "未知", 
						};
					}
				}
			}
			return "未知";
		}
	}
}
