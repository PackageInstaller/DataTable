using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum ObjectsGenerateDirection
{
	[OriginalName("ObjectsGenerateDirection_Unknow")]
	ObjectsGenerateDirection_Unknow,
	[OriginalName("ObjectsGenerateDirection_FromLeft")]
	ObjectsGenerateDirection_FromLeft,
	[OriginalName("ObjectsGenerateDirection_FromRight")]
	ObjectsGenerateDirection_FromRight,
	[OriginalName("ObjectsGenerateDirection_DoubleDirection")]
	ObjectsGenerateDirection_DoubleDirection
}
