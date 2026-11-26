using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract(Name = "ENUM_ROGUELIKE_EVENT_STATUS_TYPE")]
public enum EnumRoguelikeEventStatusType
{
	[ProtoEnum(Name = "eROGUELIKE_ES_TYPE_NONE")]
	eROGUELIKEESTYPENONE,
	[ProtoEnum(Name = "eROGUELIKE_ES_TYPE_RUNNING")]
	eROGUELIKEESTYPERUNNING,
	[ProtoEnum(Name = "eROGUELIKE_ES_TYPE_SUCCESS")]
	eROGUELIKEESTYPESUCCESS
}
