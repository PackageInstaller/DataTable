using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum KiboDuelPVPStatus
{
	[ProtoEnum(Name = "KIBO_DUEL_STATUS_NONE")]
	KiboDuelStatusNone = 0,
	[ProtoEnum(Name = "KIBO_DUEL_STATUS_QUIT")]
	KiboDuelStatusQuit = 1,
	[ProtoEnum(Name = "KIBO_DUEL_STATUS_READY")]
	KiboDuelStatusReady = 2,
	[ProtoEnum(Name = "KIBO_DUEL_STATUS_PRE_START")]
	KiboDuelStatusPreStart = 3,
	[ProtoEnum(Name = "KIBO_DUEL_STATUS_REAL_START")]
	KiboDuelStatusRealStart = 4,
	[ProtoEnum(Name = "KIBO_DUEL_STATUS_FIN")]
	KiboDuelStatusFin = 5,
	[ProtoEnum(Name = "KIBO_DUEL_STATUS_OVERTIME")]
	KiboDuelStatusOvertime = 8,
	[ProtoEnum(Name = "KIBO_DUEL_STATUS_OVERTIME_EXPIRED")]
	KiboDuelStatusOvertimeExpired = 9
}
