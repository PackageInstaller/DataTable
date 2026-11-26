using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum ChatType
{
	[ProtoEnum(Name = "CT_PersonType")]
	CTPersonType,
	[ProtoEnum(Name = "CT_GroupType")]
	CTGroupType,
	[ProtoEnum(Name = "CT_WorldType")]
	CTWorldType,
	[ProtoEnum(Name = "CT_MapType")]
	CTMapType
}
