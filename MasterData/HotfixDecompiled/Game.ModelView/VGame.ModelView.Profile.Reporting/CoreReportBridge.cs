namespace VGame.ModelView.Profile.Reporting
{
	public static class CoreReportBridge
	{
		private static ICoreReportSink sink = new EmptyCoreReportSink();

		public static void SetSink(ICoreReportSink reportSink)
		{
			int num = 1;
			ICoreReportSink coreReportSink = default;
			while (true)
			{
				switch (num)
				{
				default:
					coreReportSink = reportSink;
					if (coreReportSink == null)
					{
						coreReportSink = new EmptyCoreReportSink();
					}
					break;
				case 0:
					sink = coreReportSink;
					return;
				}
				num = 0;
			}
		}

		public static void ReportInt(string category, string key, int value)
		{
			((ICoreReportSink)(sink)).ReportInt((string)(category), (string)(key), (value));
		}

		public static void ReportString(string category, string key, string value)
		{
			((ICoreReportSink)(sink)).ReportString((string)(category), (string)(key), (string)(value));
		}
	}
}
