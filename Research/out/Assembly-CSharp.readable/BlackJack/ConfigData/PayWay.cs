using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum PayWay
{
	[OriginalName("PayWay_Unknow")]
	PayWay_Unknow,
	[OriginalName("PayWay_Cash")]
	PayWay_Cash,
	[OriginalName("PayWay_Voucher")]
	PayWay_Voucher
}
