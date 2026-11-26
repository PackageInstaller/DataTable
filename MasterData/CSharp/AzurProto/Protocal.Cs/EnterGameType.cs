using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum EnterGameType
{
	[ProtoEnum(Name = "EGT_Normal")]
	EGTNormal = 1,
	[ProtoEnum(Name = "EGT_Reconnect")]
	EGTReconnect,
	[ProtoEnum(Name = "EGT_Refresh")]
	EGTRefresh
}
