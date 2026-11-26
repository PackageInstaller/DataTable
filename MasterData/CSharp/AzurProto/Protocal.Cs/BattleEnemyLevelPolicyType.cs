using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum BattleEnemyLevelPolicyType
{
	[ProtoEnum(Name = "BELPT_WORLD_DIFFICULT")]
	BelptWorldDifficult = 1,
	[ProtoEnum(Name = "BELPT_FIX")]
	BelptFix,
	[ProtoEnum(Name = "BELPT_DUNGEON")]
	BelptDungeon,
	[ProtoEnum(Name = "BELPT_TASK")]
	BelptTask
}
