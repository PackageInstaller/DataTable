using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum GrowUpAssistChangeType
{
	[ProtoEnum(Name = "GROWUP_ASSIST_CHANGE_INVALID")]
	GrowupAssistChangeInvalid,
	[ProtoEnum(Name = "GROWUP_ASSIST_CHANGE_STARTING")]
	GrowupAssistChangeStarting,
	[ProtoEnum(Name = "GROWUP_ASSIST_CHANGE_EVENT")]
	GrowupAssistChangeEvent,
	[ProtoEnum(Name = "GROWUP_ASSIST_CHANGE_TRAIN")]
	GrowupAssistChangeTrain,
	[ProtoEnum(Name = "GROWUP_ASSIST_CHANGE_REST")]
	GrowupAssistChangeRest,
	[ProtoEnum(Name = "GROWUP_ASSIST_CHANGE_SHOP")]
	GrowupAssistChangeShop
}
