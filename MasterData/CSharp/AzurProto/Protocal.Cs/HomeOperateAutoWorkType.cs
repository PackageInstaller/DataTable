using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum HomeOperateAutoWorkType
{
	[ProtoEnum(Name = "HOAWT_ADD")]
	HoawtAdd = 1,
	[ProtoEnum(Name = "HOAWT_DEL")]
	HoawtDel
}
