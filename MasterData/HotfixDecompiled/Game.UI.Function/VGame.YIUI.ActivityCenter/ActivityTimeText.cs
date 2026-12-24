namespace VGame.YIUI.ActivityCenter
{
	internal static class ActivityTimeText
	{
		private const int PermanentTextId = 1500094;

		private const int EndedTextId = 1500004;

		private const int CountdownTextId = 1500005;

		public static string Get(ActivityData data)
		{
			object obj = data?.Cfg;
			int num = 2;
			long num2 = default;
			CActConfig cActConfig = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 = ExprUtility.Subtract((((CActConfig)(cActConfig)).EndTime * ExprUtility.Multiply((654786763), (-1431824712))), (TimeHelper.ServerNow()));
					num = ((num2 > ExprUtility.Multiply((-1691519837), (0))) ? 1 : 6);
					continue;
				case 6:
					return Lang.GetText((1500004), (((byte)(0))) != 0);
				case 0:
					num = ((!((ActivityData)(data)).IsPermanent) ? 5 : 3);
					continue;
				case 5:
					if (((CActConfig)(cActConfig)).EndTime > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 4;
						continue;
					}
					return string.Empty;
				case 3:
					return Lang.GetText((ExprUtility.Multiply((-1347840975), (-51616226))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				case 1:
				{
					TimeSpan timeSpan = TimeSpan.FromMilliseconds(num2);
					return ZString.Format((string)(Lang.GetText((1500005), (((byte)(0))) != 0)), (timeSpan.Days), (timeSpan.Hours), (timeSpan.Minutes));
				}
				}
				cActConfig = (CActConfig)obj;
				if (cActConfig == null)
				{
					return string.Empty;
				}
				num = 0;
			}
		}
	}
}
