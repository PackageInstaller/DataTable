namespace Cfg.Dungeonconf
{
	public enum EEnemyUnlockType
	{
		[OriginalName("EEnemyUnlockType_None")]
		None = 0,
		[OriginalName("EEnemyUnlockType_Character1")]
		Character1 = 1,
		[OriginalName("EEnemyUnlockType_Character2")]
		Character2 = 2,
		[OriginalName("EEnemyUnlockType_Character3")]
		Character3 = 4,
		[OriginalName("EEnemyUnlockType_VType1")]
		Vtype1 = 8,
		[OriginalName("EEnemyUnlockType_VType2")]
		Vtype2 = 16,
		[OriginalName("EEnemyUnlockType_VType3")]
		Vtype3 = 32,
		[OriginalName("EEnemyUnlockType_BoardName")]
		BoardName = 64,
		[OriginalName("EEnemyUnlockType_ActiveBond")]
		ActiveBond = 128,
		[OriginalName("EEnemyUnlockType_PresetStrategy")]
		PresetStrategy = 256,
		[OriginalName("EEnemyUnlockType_ExplosionPoint1")]
		ExplosionPoint1 = 512,
		[OriginalName("EEnemyUnlockType_ExplosionPoint2")]
		ExplosionPoint2 = 1024,
		[OriginalName("EEnemyUnlockType_ExplosionPoint3")]
		ExplosionPoint3 = 2048,
		[OriginalName("EEnemyUnlockType_All")]
		All = -1
	}
}
