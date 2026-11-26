using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum BattleEntryType
{
	[ProtoEnum(Name = "BET_COMPAIGN")]
	BetCompaign = 1,
	[ProtoEnum(Name = "BET_ROUGUE")]
	BetRougue,
	[ProtoEnum(Name = "BET_TOWER")]
	BetTower,
	[ProtoEnum(Name = "BET_INTERIMER")]
	BetInterimer,
	[ProtoEnum(Name = "BET_BATTLE_COMPAIGN")]
	BetBattleCompaign
}
