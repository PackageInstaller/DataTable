using System;

namespace HttpProto;

[Serializable]
public class Proto_getServerCsvData_shopDailyGiftData
{
	public int id;

	public int days;

	public ProtoData_UseItem[] add_items;

	public int mail_single_id;

	public int mail_multiple_id;
}
