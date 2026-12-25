using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum FaBaoLinbaoType
{
	[OriginalName("FaBaoLinbaoType_None")]
	FaBaoLinbaoType_None,
	[OriginalName("FaBaoLinbaoType_Attack")]
	FaBaoLinbaoType_Attack,
	[OriginalName("FaBaoLinbaoType_Defence")]
	FaBaoLinbaoType_Defence,
	[OriginalName("FaBaoLinbaoType_Auxiliary")]
	FaBaoLinbaoType_Auxiliary
}
