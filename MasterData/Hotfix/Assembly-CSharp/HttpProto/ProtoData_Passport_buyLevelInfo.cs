using System;

namespace HttpProto;

[Serializable]
public class ProtoData_Passport_buyLevelInfo
{
	public int level;

	public ProtoData_UseItem[] used_item_list;

	public ProtoData_UseItem[] UseItemList => used_item_list ?? new ProtoData_UseItem[0];
}
