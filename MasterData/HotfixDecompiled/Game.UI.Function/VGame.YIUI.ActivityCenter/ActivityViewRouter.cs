namespace VGame.YIUI.ActivityCenter
{
	internal static class ActivityViewRouter
	{
		private const string ActivityNameSuffix = "Activity";

		public static string ResolveResName(ActivityData data)
		{
			if (data != null)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ZString.Concat((string)(data.Type.ToString()), (string)("Activity"));
					}
					if (data.Type != EActShowType.None)
					{
						num = 1;
						continue;
					}
					break;
				}
			}
			return null;
		}
	}
}
