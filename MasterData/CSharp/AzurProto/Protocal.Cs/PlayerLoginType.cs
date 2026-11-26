using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum PlayerLoginType
{
	[ProtoEnum(Name = "PLT_LOGIN")]
	PltLogin,
	[ProtoEnum(Name = "PLT_CREATE")]
	PltCreate,
	[ProtoEnum(Name = "PLT_SHORT_RECONNECT")]
	PltShortReconnect,
	[ProtoEnum(Name = "PLT_LONG_RECONNECT")]
	PltLongReconnect,
	[ProtoEnum(Name = "PLT_SWITCH_SVR")]
	PltSwitchSvr
}
