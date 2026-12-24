namespace cfg.DungeonConf
{
	[Flags]
	public enum EBattleIntelType
	{
		None = 0,
		ExplosionPoint1 = 1,
		ExplosionPoint2 = 2,
		ExplosionPoint3 = 4,
		CharacterDetail1 = 8,
		CharacterDetail2 = 0x10,
		CharacterDetail3 = 0x20,
		Strategy1 = 0x40,
		Strategy2 = 0x80,
		Strategy3 = 0x100,
		All = -1
	}
}
