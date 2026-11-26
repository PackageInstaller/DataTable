using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum WorldMapInstanceStatusType
{
	[ProtoEnum(Name = "WMIST_CREATE")]
	WmistCreate,
	[ProtoEnum(Name = "WMIST_LOADING")]
	WmistLoading,
	[ProtoEnum(Name = "WMIST_LOADED")]
	WmistLoaded
}
