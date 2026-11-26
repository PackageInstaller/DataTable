using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum TeamV2UpdateReason
{
	[ProtoEnum(Name = "T2UR_NONE")]
	T2urNone,
	[ProtoEnum(Name = "T2UR_CREATE")]
	T2urCreate,
	[ProtoEnum(Name = "T2UR_LOGIN")]
	T2urLogin,
	[ProtoEnum(Name = "T2UR_FSM_PREPARE")]
	T2urFsmPrepare,
	[ProtoEnum(Name = "T2UR_PREPARE")]
	T2urPrepare,
	[ProtoEnum(Name = "T2UR_FSM_NORMAL")]
	T2urFsmNormal,
	[ProtoEnum(Name = "T2UR_FSM_PRE_START")]
	T2urFsmPreStart,
	[ProtoEnum(Name = "T2UR_JOIN")]
	T2urJoin,
	[ProtoEnum(Name = "T2UR_FSM_PLAY")]
	T2urFsmPlay,
	[ProtoEnum(Name = "T2UR_URGE")]
	T2urUrge,
	[ProtoEnum(Name = "T2UR_LIMIT")]
	T2urLimit,
	[ProtoEnum(Name = "T2UR_FSM_CHANGE")]
	T2urFsmChange,
	[ProtoEnum(Name = "T2UR_VOTE_CHANGE")]
	T2urVoteChange,
	[ProtoEnum(Name = "T2UR_FSM_CHANGE_SUCC")]
	T2urFsmChangeSucc,
	[ProtoEnum(Name = "T2UR_FSM_CHANGE_FAIL")]
	T2urFsmChangeFail,
	[ProtoEnum(Name = "T2UR_FSM_CHANGE_CHECK_FAIL")]
	T2urFsmChangeCheckFail,
	[ProtoEnum(Name = "T2UR_FSM_CAMCEL_PREPARE")]
	T2urFsmCamcelPrepare,
	[ProtoEnum(Name = "T2UR_WORLD_INVITE")]
	T2urWorldInvite,
	[ProtoEnum(Name = "T2UR_FSM_MATCH")]
	T2urFsmMatch,
	[ProtoEnum(Name = "T2UR_FSM_MATCH_CANCEL")]
	T2urFsmMatchCancel,
	[ProtoEnum(Name = "T2UR_FSM_MATCH_SUCC")]
	T2urFsmMatchSucc,
	[ProtoEnum(Name = "T2UR_FSM_PLAY_FINISH")]
	T2urFsmPlayFinish,
	[ProtoEnum(Name = "T2UR_TEAM_INVITE")]
	T2urTeamInvite,
	[ProtoEnum(Name = "T2UR_INIT")]
	T2urInit,
	[ProtoEnum(Name = "T2UR_CANCEL_CHANGE_TARGET")]
	T2urCancelChangeTarget,
	[ProtoEnum(Name = "T2UR_FSM_MATCH_TIMEOUT")]
	T2urFsmMatchTimeout,
	[ProtoEnum(Name = "T2UR_FSM_CHANGE_CHECK_EQUIP_BAG_FULL")]
	T2urFsmChangeCheckEquipBagFull
}
