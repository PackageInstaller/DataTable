using Google.Protobuf.Reflection;

namespace ProtoObject;

public enum BATTLE_ROOM_TYPE
{
	[OriginalName("V5")]
	V5,
	[OriginalName("PVE")]
	Pve,
	[OriginalName("PVP")]
	Pvp
}
