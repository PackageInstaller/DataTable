using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum ChasmNodeOpenCondType
{
	[OriginalName("ChasmNodeOpenCondType_None")]
	ChasmNodeOpenCondType_None,
	[OriginalName("ChasmNodeOpenCondType_SystemPoint")]
	ChasmNodeOpenCondType_SystemPoint,
	[OriginalName("ChasmNodeOpenCondType_TotalPoint")]
	ChasmNodeOpenCondType_TotalPoint
}
