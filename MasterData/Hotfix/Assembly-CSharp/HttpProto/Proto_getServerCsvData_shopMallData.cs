using System;

namespace HttpProto;

[Serializable]
public class Proto_getServerCsvData_shopMallData
{
	public int id;

	public int shop_id;

	public ProtoData_UseItem[] items;

	public string name;

	public string icon;

	public int show_order;

	public int sale;

	public int type;

	public int pay_item_id;

	public int pay_value;

	public int terms_type;

	public int terms_count;

	public int sale_value;

	public string discount_info;

	public int limit;

	public long sell_start_at;

	public long sell_end_at;

	public long sale_start_at;

	public long sale_end_at;

	public int benefit;

	public int link_id;
}
