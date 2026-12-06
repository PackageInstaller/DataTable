using System;

namespace HttpProto;

[Serializable]
public class ProtoData_EveryDayTask__get7DayAllCompleteReward
{
	public ProtoData_Item[] ITEM_LIST;

	public ProtoData_Item[] _ITEM_LIST => ITEM_LIST ?? new ProtoData_Item[0];
}
