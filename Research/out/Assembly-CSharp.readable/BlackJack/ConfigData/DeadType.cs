using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum DeadType
{
	[OriginalName("DeadType_Normal")]
	DeadType_Normal,
	[OriginalName("DeadType_KickOut")]
	DeadType_KickOut
}
