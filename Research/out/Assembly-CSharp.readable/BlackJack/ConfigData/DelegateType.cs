using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum DelegateType
{
	[OriginalName("DelegateType_None")]
	DelegateType_None,
	[OriginalName("DelegateType_Normal")]
	DelegateType_Normal,
	[OriginalName("DelegateType_Assist")]
	DelegateType_Assist
}
