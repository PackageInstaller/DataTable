namespace VGame.ModelView.Profile.PlatformPerformance
{
	public interface IBattleProfileSetting : ITabletProfileSetting
	{
		bool UsesBattleProfile { get; }

		void CopyOutOfBattleToBattle(PlatformKind platform);

		void FillMissingBattleLevels(PlatformKind platform);
	}
}
