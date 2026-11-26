using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract(Name = "ACTIVITYCREDITCARD_CHANGE_TYPE")]
public enum ActivitycreditcardChangeType
{
	[ProtoEnum(Name = "CHANGE_TYPE_NONE")]
	ChangeTypeNone,
	[ProtoEnum(Name = "CHANGE_TYPE_1")]
	ChangeType1,
	[ProtoEnum(Name = "CHANGE_TYPE_2")]
	ChangeType2,
	[ProtoEnum(Name = "CHANGE_TYPE_3")]
	ChangeType3,
	[ProtoEnum(Name = "CHANGE_TYPE_4")]
	ChangeType4,
	[ProtoEnum(Name = "CHANGE_TYPE_5")]
	ChangeType5,
	[ProtoEnum(Name = "CHANGE_TYPE_6")]
	ChangeType6,
	[ProtoEnum(Name = "CHANGE_TYPE_7")]
	ChangeType7,
	[ProtoEnum(Name = "CHANGE_TYPE_8")]
	ChangeType8,
	[ProtoEnum(Name = "CHANGE_TYPE_MAX")]
	ChangeTypeMax
}
