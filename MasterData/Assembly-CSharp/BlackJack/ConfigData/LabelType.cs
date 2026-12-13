using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum LabelType
{
	[OriginalName("LabelType_None")]
	LabelType_None,
	[OriginalName("LabelType_FixedTime")]
	LabelType_FixedTime,
	[OriginalName("LabelType_Recommand")]
	LabelType_Recommand,
	[OriginalName("LabelType_Discount")]
	LabelType_Discount,
	[OriginalName("LabelType_FirstDiscount")]
	LabelType_FirstDiscount
}
