using System;

namespace HttpProto;

[Serializable]
public class Protodata_buyPropsReturn
{
	public int num = -1;

	public int limit = -1;

	public ProtoData_UseItem[] usedItemList;

	public ProtoData_Item[] getItemList;

	public ProtoData_UseItem[] _usedItemList => usedItemList ?? new ProtoData_UseItem[0];

	public ProtoData_Item[] _getItemList => getItemList ?? new ProtoData_Item[0];
}
