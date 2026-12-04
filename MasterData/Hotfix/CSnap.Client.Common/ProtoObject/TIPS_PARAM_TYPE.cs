using Google.Protobuf.Reflection;

namespace ProtoObject;

public enum TIPS_PARAM_TYPE
{
	[OriginalName("TIPS_PT_None")]
	TipsPtNone,
	[OriginalName("TIPS_PT_STRING")]
	TipsPtString,
	[OriginalName("TIPS_PT_INT32_NUM")]
	TipsPtInt32Num,
	[OriginalName("TIPS_PT_INT64_NUM")]
	TipsPtInt64Num,
	[OriginalName("TIPS_PT_ITEM_MAP")]
	TipsPtItemMap,
	[OriginalName("TIPS_PT_BEHAVIOR_LIMIT")]
	TipsPtBehaviorLimit
}
