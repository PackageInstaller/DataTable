using System;

namespace HttpProto;

[Serializable]
public class ProtoData_Pay__transaction
{
	public string id;

	public string product_id;

	public string product_name;

	public string channel_id;

	public int amount;

	public int item_id;

	public int num;

	public int type;

	public int user_id;

	public int status;

	public int shop_id;

	public int pay_act_id;

	public string platform_order_no;

	public long created_at;

	public long updated_at;

	public string zone_id;

	public int server_id;

	public int user_device;

	public int user_level;

	public int user_vip;
}
