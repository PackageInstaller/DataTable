using System;

namespace HttpProto;

[Serializable]
public class ProtoData_Mail_Receive_Data
{
	public int[] successList;

	public ProtoData_Item[] itemList;

	public int[] _successList => successList ?? new int[0];

	public ProtoData_Item[] _itemList => itemList ?? new ProtoData_Item[0];
}
