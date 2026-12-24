namespace VGame.Battle.Model
{
	[Flags]
	public enum BattleThreadBlockReason
	{
		None = 0,
		ContextMissing = 2,
		ContextAlreadyRunning = 4,
		LegacyEventSystem = 8,
		LegacyTimer = 0x10,
		LegacyEngineTime = 0x20,
		LegacyConfig = 0x40,
		LegacyResourceLoader = 0x80,
		LegacyEntityStore = 0x100,
		LegacyLog = 0x200,
		ThreadViolation = 0x2000,
		LoadingWorkerActive = 0x8000
	}
}
