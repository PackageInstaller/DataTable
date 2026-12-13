using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum RechargeType
{
	[OriginalName("RechargeType_Unknow")]
	RechargeType_Unknow,
	[OriginalName("RechargeType_Cash")]
	RechargeType_Cash,
	[OriginalName("RechargeType_DeiliverVoucherByCBT")]
	RechargeType_DeiliverVoucherByCBT,
	[OriginalName("RechargeType_DeliverVoucherByCompensation")]
	RechargeType_DeliverVoucherByCompensation,
	[OriginalName("RechargeType_DeliverVoucherByBilling")]
	RechargeType_DeliverVoucherByBilling,
	[OriginalName("RechargeType_UseVoucher")]
	RechargeType_UseVoucher,
	[OriginalName("RechargeType_VoucherDeductionByBilling")]
	RechargeType_VoucherDeductionByBilling
}
