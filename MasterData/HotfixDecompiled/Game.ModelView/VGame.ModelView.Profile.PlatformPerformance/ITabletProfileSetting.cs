namespace VGame.ModelView.Profile.PlatformPerformance
{
	public interface ITabletProfileSetting
	{
		void CopyInheritedToTablet(PlatformKind platform, bool battle);

		void FillMissingTabletLevels(PlatformKind platform, bool battle);
	}
}
