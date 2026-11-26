using ProtoBuf;

namespace Protocal.Enum;

[ProtoContract]
public enum PlatformPayStatus
{
	[ProtoEnum(Name = "PPS_UNPAID")]
	PpsUnpaid = 1,
	[ProtoEnum(Name = "PPS_PAYMENT_SUCCESSFUL")]
	PpsPaymentSuccessful,
	[ProtoEnum(Name = "PPS_PAYMENT_CLOSED")]
	PpsPaymentClosed,
	[ProtoEnum(Name = "PPS_REFUND_SUCCESSFUL")]
	PpsRefundSuccessful
}
