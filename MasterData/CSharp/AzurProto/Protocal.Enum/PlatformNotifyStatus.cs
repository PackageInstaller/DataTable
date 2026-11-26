using ProtoBuf;

namespace Protocal.Enum;

[ProtoContract]
public enum PlatformNotifyStatus
{
	[ProtoEnum(Name = "PNS_UNSHIPPED")]
	PnsUnshipped = 1,
	[ProtoEnum(Name = "PNS_SHIPPED")]
	PnsShipped = 2,
	[ProtoEnum(Name = "PNS_SHIPPING_ERROR")]
	PnsShippingError = 4
}
