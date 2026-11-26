using ProtoBuf;

namespace Protocal.Enum;

[ProtoContract]
public enum GameServerPaymentShippingStatus
{
	[ProtoEnum(Name = "GSPSS_NOT_PAID")]
	GspssNotPaid,
	[ProtoEnum(Name = "GSPSS_UNSHIPPED")]
	GspssUnshipped,
	[ProtoEnum(Name = "GSPSS_SHIPPED")]
	GspssShipped
}
