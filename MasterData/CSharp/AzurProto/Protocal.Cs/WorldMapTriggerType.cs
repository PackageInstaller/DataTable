using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum WorldMapTriggerType
{
	[ProtoEnum(Name = "WMTT_NONE")]
	WmttNone,
	[ProtoEnum(Name = "WMTT_BATTLE")]
	WmttBattle,
	[ProtoEnum(Name = "WMTT_QUEST_START")]
	WmttQuestStart,
	[ProtoEnum(Name = "WMTT_QUEST_FINISH")]
	WmttQuestFinish,
	[ProtoEnum(Name = "WMTT_INTERACT")]
	WmttInteract,
	[ProtoEnum(Name = "WMTT_STEP")]
	WmttStep
}
