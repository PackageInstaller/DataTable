using System;

namespace HttpProto;

[Serializable]
public class Proto_Character__awaken_DATA
{
	public ProtoData_UseItem[] useItemList;

	public int awaken;

	public ProtoData_UseItem[] _useItemList => useItemList ?? new ProtoData_UseItem[0];
}
