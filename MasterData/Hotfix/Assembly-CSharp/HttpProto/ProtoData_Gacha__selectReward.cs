using System;

namespace HttpProto;

[Serializable]
public class ProtoData_Gacha__selectReward
{
	public ProtoData_Item[] addItemList;

	public ProtoData_Gacha__characterInfo character;

	public ProtoData_Item[] AddItemList => addItemList ?? new ProtoData_Item[0];
}
