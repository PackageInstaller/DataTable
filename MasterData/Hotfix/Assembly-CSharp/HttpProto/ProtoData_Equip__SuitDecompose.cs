using System;

namespace HttpProto;

[Serializable]
public class ProtoData_Equip__SuitDecompose
{
	public ProtoData_Item[] addItemList;

	public ProtoData_UseItem[] useItemList;

	public ProtoData_Item[] _addItemList => addItemList ?? new ProtoData_Item[0];

	public ProtoData_UseItem[] _useItemList => useItemList ?? new ProtoData_UseItem[0];
}
