using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum ActorSign
{
	[OriginalName("ActorSign_Unknow")]
	ActorSign_Unknow = 0,
	[OriginalName("ActorSign_Fire")]
	ActorSign_Fire = 1,
	[OriginalName("ActorSign_Ice")]
	ActorSign_Ice = 2,
	[OriginalName("ActorSign_Electricity")]
	ActorSign_Electricity = 4,
	[OriginalName("ActorSign_Light")]
	ActorSign_Light = 8,
	[OriginalName("ActorSign_Shadow")]
	ActorSign_Shadow = 0x10,
	[OriginalName("ActorSign_None")]
	ActorSign_None = 0x20,
	[OriginalName("ActorSign_Dusk")]
	ActorSign_Dusk = 0x40,
	[OriginalName("ActorSign_God")]
	ActorSign_God = 0x80,
	[OriginalName("ActorSign_Demon")]
	ActorSign_Demon = 0x100,
	[OriginalName("ActorSign_Any")]
	ActorSign_Any = 0x200
}
