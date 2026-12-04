using Google.Protobuf.Reflection;

namespace ProtoObject;

public enum USER_BATTLE_STATE
{
	[OriginalName("NONE")]
	None,
	[OriginalName("PREPARE")]
	Prepare,
	[OriginalName("BATTLE")]
	Battle
}
