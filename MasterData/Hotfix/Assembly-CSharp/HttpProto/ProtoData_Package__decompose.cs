using System;

namespace HttpProto;

[Serializable]
public class ProtoData_Package__decompose
{
	public ProtoData_UseItem[] useItemList;

	public ProtoData_Item[] addItemList;

	public ProtoData_UseItem[] _USE_ITEMLIST => useItemList ?? new ProtoData_UseItem[0];

	public ProtoData_Item[] _GET_ITEMLIST => addItemList ?? new ProtoData_Item[0];
}
