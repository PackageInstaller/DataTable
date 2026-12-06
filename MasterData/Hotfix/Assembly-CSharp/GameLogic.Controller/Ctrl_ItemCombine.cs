using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.Model;

namespace GameLogic.Controller;

public class Ctrl_ItemCombine : UIController<ItemCombineModel>
{
	public void GetItemCombineList(CombineType type, List<GameData_ItemCombine> itemCombineList)
	{
		itemCombineList.Clear();
		Singleton<DataHub>.Get().GetDataList(out List<GameData_ItemCombine> dataList);
		for (int num = dataList.Count - 1; num >= 0; num--)
		{
			GameData_ItemCombine gameData_ItemCombine = dataList.get_Item(num);
			if (gameData_ItemCombine.Flag == type)
			{
				itemCombineList.Add(gameData_ItemCombine);
			}
		}
	}

	public void GetEquipSuitGroup(int type, List<GameData_EquipSuitGroup> equipSuitGroupDatas)
	{
		equipSuitGroupDatas.Clear();
		Singleton<DataHub>.Get().GetDataList(out List<GameData_EquipSuitGroup> dataList);
		for (int num = dataList.Count - 1; num >= 0; num--)
		{
			GameData_EquipSuitGroup item = dataList.get_Item(num);
			if (dataList.get_Item(num).type == type)
			{
				equipSuitGroupDatas.Add(item);
			}
		}
	}

	protected override void SubscribeSignal()
	{
	}

	protected override void UnsubscribeSignal()
	{
	}
}
