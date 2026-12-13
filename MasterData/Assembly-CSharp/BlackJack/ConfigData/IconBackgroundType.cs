using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum IconBackgroundType
{
	[OriginalName("IconBackgroundType_Good")]
	IconBackgroundType_Good,
	[OriginalName("IconBackgroundType_Bad")]
	IconBackgroundType_Bad,
	[OriginalName("IconBackgroundType_Immune")]
	IconBackgroundType_Immune,
	[OriginalName("IconBackgroundType_Other")]
	IconBackgroundType_Other,
	[OriginalName("IconBackgroundType_Special")]
	IconBackgroundType_Special
}
