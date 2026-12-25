using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum FaBaoType
{
	[OriginalName("FaBaoType_None")]
	FaBaoType_None,
	[OriginalName("FaBaoType_Development")]
	FaBaoType_Development,
	[OriginalName("FaBaoType_Challenge")]
	FaBaoType_Challenge
}
