using System;

namespace HttpProto;

[Serializable]
public class ProtoData_vrPay__getPayResult
{
	public int sucess;

	public int iap_id;

	public ProtoData_Item[] item;

	public ProtoData_vrPay__shopInfo shop_info;

	public ProtoData_MonthCard__buy mothly_card;

	public ProtoData_vrPay_Passport passport;

	public int pay_total;

	public int amount_cny;
}
