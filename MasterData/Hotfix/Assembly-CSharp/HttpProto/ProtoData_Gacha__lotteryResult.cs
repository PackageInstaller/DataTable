using System;

namespace HttpProto;

[Serializable]
public class ProtoData_Gacha__lotteryResult
{
	public ProtoData_Gacha__gotCard[] lotteryList;

	public ProtoData_Item[] usedItemList;

	public ProtoData_Gacha__gotCard[] _GET_ITEM_LIST => lotteryList ?? new ProtoData_Gacha__gotCard[0];

	public ProtoData_Item[] _USE_ITEM_LIST => usedItemList ?? new ProtoData_Item[0];
}
