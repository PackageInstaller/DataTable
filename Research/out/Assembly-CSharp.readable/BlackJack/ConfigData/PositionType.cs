using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum PositionType
{
	[OriginalName("PositionType_vacancy")]
	PositionType_vacancy,
	[OriginalName("PositionType_Left")]
	PositionType_Left,
	[OriginalName("PositionType_Right")]
	PositionType_Right,
	[OriginalName("PositionType_Center")]
	PositionType_Center
}
