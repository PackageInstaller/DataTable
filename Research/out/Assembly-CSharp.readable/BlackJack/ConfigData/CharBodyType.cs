using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum CharBodyType
{
	[OriginalName("CharBodyType_Light")]
	CharBodyType_Light,
	[OriginalName("CharBodyType_Medium")]
	CharBodyType_Medium,
	[OriginalName("CharBodyType_Heavy")]
	CharBodyType_Heavy
}
