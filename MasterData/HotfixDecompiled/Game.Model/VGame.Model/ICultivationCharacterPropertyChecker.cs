namespace VGame.Model
{
	public interface ICultivationCharacterPropertyChecker : IDisposable
	{
		CultivationCheckerComponent Owner { get; set; }

		bool Changed { get; }

		void Prepare();

		void CheckAndApply(CultivationCharacterData prevCharacter, ZoneCultivateNotifyCharacterInfoDetailInfo nextCharacter);

		void Notify(int notifyCmdID);
	}
}
