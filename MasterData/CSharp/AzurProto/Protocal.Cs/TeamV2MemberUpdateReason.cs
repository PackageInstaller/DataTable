using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum TeamV2MemberUpdateReason
{
	[ProtoEnum(Name = "T2MUR_NONE")]
	T2murNone,
	[ProtoEnum(Name = "T2MUR_LOGIN")]
	T2murLogin,
	[ProtoEnum(Name = "T2MUR_OFFLINE")]
	T2murOffline,
	[ProtoEnum(Name = "T2MUR_JOIN")]
	T2murJoin,
	[ProtoEnum(Name = "T2MUR_DATA_CHANGE")]
	T2murDataChange,
	[ProtoEnum(Name = "T2MUR_PLAY")]
	T2murPlay
}
