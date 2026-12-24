namespace cfg.DungeonConf
{
	[Flags]
	public enum EBattleResultType
	{
		NotCare = 0,
		Victory = 1,
		Defeat = 2,
		PerfectVictory = Victory | Defeat,
		PerfectDefeat = 4
	}
}
