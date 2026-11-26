using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum WorldMapFieldStatusType
{
	[ProtoEnum(Name = "WMFST_CLOSE")]
	WmfstClose = 1,
	[ProtoEnum(Name = "WMFST_OPEN")]
	WmfstOpen,
	[ProtoEnum(Name = "WMFST_CROP")]
	WmfstCrop
}
