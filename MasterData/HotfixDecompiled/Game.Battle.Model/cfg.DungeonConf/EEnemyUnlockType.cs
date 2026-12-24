namespace cfg.DungeonConf
{
	[Flags]
	public enum EEnemyUnlockType
	{
		None = 0,
		Character1 = 1,
		Character2 = 2,
		Character3 = 4,
		VType1 = 8,
		VType2 = 0x10,
		VType3 = 0x20,
		BoardName = 0x40,
		ActiveBond = 0x80,
		PresetStrategy = 0x100,
		ExplosionPoint1 = 0x200,
		ExplosionPoint2 = 0x400,
		ExplosionPoint3 = 0x800,
		All = -1
	}
}
