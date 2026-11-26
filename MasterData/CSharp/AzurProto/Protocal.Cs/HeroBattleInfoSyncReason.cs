using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum HeroBattleInfoSyncReason
{
	[ProtoEnum(Name = "HBISR_COMMON")]
	HbisrCommon,
	[ProtoEnum(Name = "HBISR_TRANS_POINT")]
	HbisrTransPoint,
	[ProtoEnum(Name = "HBISR_ACED")]
	HbisrAced,
	[ProtoEnum(Name = "HBISR_CHARGE")]
	HbisrCharge,
	[ProtoEnum(Name = "HBISR_DUNGEON_ENTRUST")]
	HbisrDungeonEntrust,
	[ProtoEnum(Name = "HBISR_FSM_FIGHT_TO_NORMAL")]
	HbisrFsmFightToNormal
}
