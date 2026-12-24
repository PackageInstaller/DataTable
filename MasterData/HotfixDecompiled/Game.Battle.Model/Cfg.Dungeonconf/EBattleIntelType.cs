namespace Cfg.Dungeonconf
{
	public enum EBattleIntelType
	{
		[OriginalName("EBattleIntelType_None")]
		None = 0,
		[OriginalName("EBattleIntelType_ExplosionPoint1")]
		ExplosionPoint1 = 1,
		[OriginalName("EBattleIntelType_ExplosionPoint2")]
		ExplosionPoint2 = 2,
		[OriginalName("EBattleIntelType_ExplosionPoint3")]
		ExplosionPoint3 = 4,
		[OriginalName("EBattleIntelType_CharacterDetail1")]
		CharacterDetail1 = 8,
		[OriginalName("EBattleIntelType_CharacterDetail2")]
		CharacterDetail2 = 16,
		[OriginalName("EBattleIntelType_CharacterDetail3")]
		CharacterDetail3 = 32,
		[OriginalName("EBattleIntelType_Strategy1")]
		Strategy1 = 64,
		[OriginalName("EBattleIntelType_Strategy2")]
		Strategy2 = 128,
		[OriginalName("EBattleIntelType_Strategy3")]
		Strategy3 = 256,
		[OriginalName("EBattleIntelType_All")]
		All = -1
	}
}
