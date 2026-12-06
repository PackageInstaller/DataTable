using System;

namespace HttpProto;

[Serializable]
public class ProtoData_ItemExchange__exchanged
{
	public ProtoData_UseItem[] useItemList;

	public ProtoData_Item[] getItemList;

	public ProtoData_UseItem[] _USE_ITEMLIST => useItemList ?? new ProtoData_UseItem[0];

	public ProtoData_Item[] _GET_ITEMLIST => getItemList ?? new ProtoData_Item[0];
}
