using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum PetStationedWorkStatusType
{
	[ProtoEnum(Name = "PSWST_NONE")]
	PswstNone,
	[ProtoEnum(Name = "PSWST_HOME_REST")]
	PswstHomeRest,
	[ProtoEnum(Name = "PSWST_HOME_WORK")]
	PswstHomeWork,
	[ProtoEnum(Name = "PSWST_WILD_REST")]
	PswstWildRest,
	[ProtoEnum(Name = "PSWST_WILD_WORK")]
	PswstWildWork,
	[ProtoEnum(Name = "PSWST_FIELD_WORK")]
	PswstFieldWork,
	[ProtoEnum(Name = "PSWST_RANCH_WORK")]
	PswstRanchWork,
	[ProtoEnum(Name = "PSWST_CENTER")]
	PswstCenter
}
