using ProtoBuf;

namespace Protocal.Enum;

[ProtoContract]
public enum GameLoginDef
{
	[ProtoEnum(Name = "GLD_WAIT_RECONNECT_TIME")]
	GldWaitReconnectTime = 40
}
