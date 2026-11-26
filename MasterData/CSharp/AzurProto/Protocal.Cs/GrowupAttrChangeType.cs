using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract(Name = "GROWUP_ATTR_CHANGE_TYPE")]
public enum GrowupAttrChangeType
{
	[ProtoEnum(Name = "GROWUP_ATTR_CHANGE_NONE")]
	GrowupAttrChangeNone,
	[ProtoEnum(Name = "GROWUP_ATTR_CHANGE_TRAIN")]
	GrowupAttrChangeTrain,
	[ProtoEnum(Name = "GROWUP_ATTR_CHANGE_EVENT")]
	GrowupAttrChangeEvent,
	[ProtoEnum(Name = "GROWUP_ATTR_CHANGE_TRIAL")]
	GrowupAttrChangeTrial,
	[ProtoEnum(Name = "GROWUP_ATTR_CHANGE_SHOP")]
	GrowupAttrChangeShop,
	[ProtoEnum(Name = "GROWUP_ATTR_CHANGE_MAX")]
	GrowupAttrChangeMax
}
