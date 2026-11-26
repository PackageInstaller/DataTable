using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum HomeBuildingID
{
	[ProtoEnum(Name = "FIELD_BUILDING")]
	FieldBuilding = 20161,
	[ProtoEnum(Name = "GOOD_FIELD_BULDING")]
	GoodFieldBulding = 20331
}
