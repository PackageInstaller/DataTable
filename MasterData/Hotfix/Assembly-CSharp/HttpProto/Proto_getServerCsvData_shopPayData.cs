using System;

namespace HttpProto;

[Serializable]
public class Proto_getServerCsvData_shopPayData
{
	public int id;

	public int shop_id;

	public int type;

	public string product_key;

	public string product_name;

	public string icon;

	public int amount_cny;

	public int amount_usd;

	public int amount_mop;

	public int amount_hkd;

	public int amount_twd;

	public int item_id;

	public int item_num;

	public int double_num;

	public int more_num;
}
