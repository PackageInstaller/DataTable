namespace VGame.Battle.Model
{
	[Flags]
	public enum BattleLegacyService
	{
		None = 0,
		EventSystem = 1,
		LogicTimer = 2,
		EngineTime = 4,
		ConfigManager = 8,
		ResourceLoader = 0x10,
		EntityStore = 0x20,
		Log = 0x40
	}
}
