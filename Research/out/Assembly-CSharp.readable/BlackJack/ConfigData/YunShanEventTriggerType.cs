using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum YunShanEventTriggerType
{
	[OriginalName("YunShanEventTriggerType_None")]
	YunShanEventTriggerType_None,
	[OriginalName("YunShanEventTriggerType_Battle")]
	YunShanEventTriggerType_Battle,
	[OriginalName("YunShanEventTriggerType_Dialogue")]
	YunShanEventTriggerType_Dialogue,
	[OriginalName("YunShanEventTriggerType_Puzzle")]
	YunShanEventTriggerType_Puzzle
}
