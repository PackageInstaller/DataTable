using System;

namespace HttpProto;

[Serializable]
public class ProtoData_Equip__SuitRerollResult
{
	public ProtoData_Item changeAttr;

	public ProtoData_UseItem[] useItemList;

	public ProtoData_UseItem[] _useItemList => useItemList ?? new ProtoData_UseItem[0];
}
