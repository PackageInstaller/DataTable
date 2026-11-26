using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum CommonOrganizedDataType
{
	[ProtoEnum(Name = "CommonOrganizedData_Abyss")]
	CommonOrganizedDataAbyss
}
