namespace VGame.ModelView.Profile.Reporting
{
	public sealed class EmptyCoreReportSink : ICoreReportSink
	{
		public void ReportInt(string category, string key, int value)
		{
		}

		public void ReportString(string category, string key, string value)
		{
		}
	}
}
