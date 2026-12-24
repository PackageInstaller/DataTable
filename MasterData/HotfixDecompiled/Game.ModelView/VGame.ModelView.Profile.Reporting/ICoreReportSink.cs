namespace VGame.ModelView.Profile.Reporting
{
	public interface ICoreReportSink
	{
		void ReportInt(string category, string key, int value);

		void ReportString(string category, string key, string value);
	}
}
