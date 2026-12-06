using System;

namespace HttpProto;

[Serializable]
public class ProtoData_Equip__Promote
{
	public ProtoData_UseItem[] useItemList;

	public ProtoData_Item[] restExpItems;

	public ProtoData_ChangeAttribute changeAttr;

	public ProtoData_UseItem[] _useItemList => useItemList ?? new ProtoData_UseItem[0];
}
