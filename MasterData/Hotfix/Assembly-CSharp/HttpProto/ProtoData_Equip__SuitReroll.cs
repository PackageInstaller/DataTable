using System;

namespace HttpProto;

[Serializable]
public class ProtoData_Equip__SuitReroll
{
	public ProtoData_Item changeAttr;

	public ProtoData_Item[] useItemList;

	public ProtoData_Item[] _useItemList => useItemList ?? new ProtoData_Item[0];
}
