using System;

namespace HttpProto;

[Serializable]
public class ProtoData_Package_optionalGiftData
{
	public ProtoData_Item[] add_item_list;

	public ProtoData_UseItem[] used_item_list;

	public ProtoData_Item[] AddItemList => add_item_list ?? new ProtoData_Item[0];

	public ProtoData_UseItem[] UseItemList => used_item_list ?? new ProtoData_UseItem[0];
}
