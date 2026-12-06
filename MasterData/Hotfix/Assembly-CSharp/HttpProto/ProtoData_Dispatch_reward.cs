using System;

namespace HttpProto;

[Serializable]
public class ProtoData_Dispatch_reward
{
	public ProtoData_Item[] itemList;

	public bool isRemove;

	public ProtoData_Dispatch_entry newData;
}
