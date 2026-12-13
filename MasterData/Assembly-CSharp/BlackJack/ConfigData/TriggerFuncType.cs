using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum TriggerFuncType
{
	[OriginalName("TriggerFuncType_None")]
	TriggerFuncType_None,
	[OriginalName("TriggerFuncType_Operator")]
	TriggerFuncType_Operator,
	[OriginalName("TriggerFuncType_Stay")]
	TriggerFuncType_Stay,
	[OriginalName("TriggerFuncType_StayImm")]
	TriggerFuncType_StayImm,
	[OriginalName("TriggerFuncType_Enter")]
	TriggerFuncType_Enter,
	[OriginalName("TriggerFuncType_UnoccupyImm")]
	TriggerFuncType_UnoccupyImm
}
