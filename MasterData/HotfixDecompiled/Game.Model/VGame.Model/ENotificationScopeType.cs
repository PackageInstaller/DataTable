namespace VGame.Model
{
	[Flags]
	public enum ENotificationScopeType
	{
		None = 0,
		Lobby = 1,
		Cultivation = 2,
		CultivationBattle = 4,
		CultivationStageTips = 8,
		Coach = 0x10,
		All = -1
	}
}
