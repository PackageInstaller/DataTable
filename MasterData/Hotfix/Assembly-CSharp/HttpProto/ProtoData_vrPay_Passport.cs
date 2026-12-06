using System;

namespace HttpProto;

[Serializable]
public class ProtoData_vrPay_Passport
{
	public int level;

	public int pay;

	public ProtoData_Item[] add_item_list;
}
