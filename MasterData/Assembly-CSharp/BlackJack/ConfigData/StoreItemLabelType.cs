using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum StoreItemLabelType
{
	[OriginalName("StoreItemLabelType_None")]
	StoreItemLabelType_None,
	[OriginalName("StoreItemLabelType_FixedTime")]
	StoreItemLabelType_FixedTime,
	[OriginalName("StoreItemLabelType_Recommand")]
	StoreItemLabelType_Recommand,
	[OriginalName("StoreItemLabelType_Discount")]
	StoreItemLabelType_Discount,
	[OriginalName("StoreItemLabelType_FirstDiscount")]
	StoreItemLabelType_FirstDiscount,
	[OriginalName("StoreItemLabelType_LimitLabelSpec")]
	StoreItemLabelType_LimitLabelSpec,
	[OriginalName("StoreItemLabelType_PeakArena")]
	StoreItemLabelType_PeakArena
}
