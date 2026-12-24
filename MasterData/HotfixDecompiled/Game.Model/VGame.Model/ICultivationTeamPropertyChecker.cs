namespace VGame.Model
{
	public interface ICultivationTeamPropertyChecker : IDisposable
	{
		CultivationCheckerComponent Owner { get; set; }

		bool Changed { get; }

		void Prepare();

		void CheckAndApply(ZoneCultivatInfoMsg nextTeamInfo, int notifyCmdID);

		void Notify(int notifyCmdID);
	}
}
