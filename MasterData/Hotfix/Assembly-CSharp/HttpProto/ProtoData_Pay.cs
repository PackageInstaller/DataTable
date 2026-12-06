using System;

namespace HttpProto;

[Serializable]
public class ProtoData_Pay
{
	public int id;

	public string channel_id;

	public string product_name;

	public string product_id;

	public int amount;

	public int item_id;

	public int num;

	public int type;

	public int sale;

	public string icon;

	public int fake_item_id;

	public int shop_id;
}
