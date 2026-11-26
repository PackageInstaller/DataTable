using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum HomeResidentSpecialWorkType
{
	[ProtoEnum(Name = "HRSW_SCIENCE")]
	HrswScience = 1,
	[ProtoEnum(Name = "HRSW_MAX")]
	HrswMax
}
