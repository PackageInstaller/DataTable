namespace VGame.ModelView.Profile.Reporting
{
	public sealed class SdkCoreReportSink : ICoreReportSink
	{
		public void ReportInt(string category, string key, int value)
		{
			int num = 2;
			ReportSDKModule reportSDKModule = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					((ReportSDKModule)(reportSDKModule)).SetReportValue((string)(category), (string)(key), (value));
					return;
				}
				ReportSDKModule reportSDKModule2 = ((SDKManager)(SDKManager.Instance)).GetModule<ReportSDKModule>();
				if (reportSDKModule2 == null)
				{
					reportSDKModule = reportSDKModule2;
					num = 1;
				}
				else
				{
					reportSDKModule = reportSDKModule2;
					num = 0;
				}
			}
		}

		public void ReportString(string category, string key, string value)
		{
			int num = 1;
			ReportSDKModule reportSDKModule = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					((ReportSDKModule)(reportSDKModule)).SetReportValue((string)(category), (string)(key), (string)(value));
					return;
				}
				ReportSDKModule reportSDKModule2 = ((SDKManager)(SDKManager.Instance)).GetModule<ReportSDKModule>();
				if (reportSDKModule2 == null)
				{
					reportSDKModule = reportSDKModule2;
					num = 0;
				}
				else
				{
					reportSDKModule = reportSDKModule2;
					num = 2;
				}
			}
		}
	}
}
