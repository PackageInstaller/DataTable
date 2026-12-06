using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;

namespace GameLogic.UI;

public class UICtrl_LevelResult_reward : MonoBehaviour
{
	public Transform uiTrans_addTo;

	public UIPanel uiPanel;

	public UIGrid uiGrid;

	private List<UIComponent_item> _listComponent = new List<UIComponent_item>();

	public void ClearComponent()
	{
		for (int i = 0; i < _listComponent.Count; i++)
		{
			GLMisc.ReleaseUIComponent(_listComponent.get_Item(i));
		}
		_listComponent.Clear();
	}

	public void RefreshData(List<ProtoData_Item> listFirstItem, List<ProtoData_Item> listCommonItem, List<ProtoData_Item> listEffectItem, List<ProtoData_Item> listExtraItem, List<ProtoData_Item> listStarItem, List<int> starStateList)
	{
		ClearComponent();
		UpdateUI(listFirstItem, listCommonItem, listEffectItem, listExtraItem, listStarItem, starStateList);
	}

	private void UpdateUI(List<ProtoData_Item> listFirstItem, List<ProtoData_Item> listCommonItem, List<ProtoData_Item> listEffectItem, List<ProtoData_Item> listExtraItem, List<ProtoData_Item> listStarItem, List<int> starStateList)
	{
		if (listFirstItem != null)
		{
			for (int i = 0; i < listFirstItem.Count; i++)
			{
				if (listFirstItem.get_Item(i) != null)
				{
					GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(listFirstItem.get_Item(i).cItemId);
					if (data != null && data.itemType != 4)
					{
						CompItemData compData = new CompItemData(listFirstItem.get_Item(i));
						CreateComponent(compData).SetRewardTag(0);
					}
				}
			}
		}
		if (listStarItem != null)
		{
			int rewardTag = -1;
			if (starStateList != null)
			{
				for (int j = 0; j < starStateList.Count; j++)
				{
					if (starStateList.get_Item(j) == 1)
					{
						rewardTag = j + 1;
					}
				}
			}
			for (int k = 0; k < listStarItem.Count; k++)
			{
				if (listStarItem.get_Item(k) != null)
				{
					GameData_Item data2 = Singleton<DataHub>.Get().GetData<GameData_Item>(listStarItem.get_Item(k).cItemId);
					if (data2 != null && data2.itemType != 4)
					{
						CompItemData compData2 = new CompItemData(listStarItem.get_Item(k));
						CreateComponent(compData2).SetRewardTag(rewardTag);
					}
				}
			}
		}
		if (listEffectItem != null)
		{
			for (int l = 0; l < listEffectItem.Count; l++)
			{
				if (listEffectItem.get_Item(l) != null)
				{
					GameData_Item data3 = Singleton<DataHub>.Get().GetData<GameData_Item>(listEffectItem.get_Item(l).cItemId);
					if (data3 != null && data3.itemType != 4)
					{
						CompItemData compData3 = new CompItemData(listEffectItem.get_Item(l));
						CreateComponent(compData3);
					}
				}
			}
		}
		if (listExtraItem != null)
		{
			for (int m = 0; m < listExtraItem.Count; m++)
			{
				if (listExtraItem.get_Item(m) == null)
				{
					continue;
				}
				GameData_Item data4 = Singleton<DataHub>.Get().GetData<GameData_Item>(listExtraItem.get_Item(m).cItemId);
				if (data4 != null && data4.itemType != 4)
				{
					CompItemData compData4 = new CompItemData(listExtraItem.get_Item(m));
					UIComponent_item uIComponent_item = CreateComponent(compData4);
					if (uIComponent_item != null)
					{
						uIComponent_item.SetExtra(isExtra: true);
					}
				}
			}
		}
		if (listCommonItem != null)
		{
			for (int n = 0; n < listCommonItem.Count; n++)
			{
				if (listCommonItem.get_Item(n) != null)
				{
					GameData_Item data5 = Singleton<DataHub>.Get().GetData<GameData_Item>(listCommonItem.get_Item(n).cItemId);
					if (data5 != null && data5.itemType != 4)
					{
						CompItemData compData5 = new CompItemData(listCommonItem.get_Item(n));
						CreateComponent(compData5);
					}
				}
			}
		}
		uiGrid.Reposition();
	}

	private UIComponent_item CreateComponent(CompItemData compData)
	{
		if (!compData.Valid())
		{
			return null;
		}
		UIComponent_item uIComponent = GLMisc.GetUIComponent<UIComponent_item>(Name_UIComponent.UIComponent_item, uiTrans_addTo);
		if (uIComponent == null)
		{
			return null;
		}
		uIComponent.gameObject.name = Name_UIComponent.UIComponent_levelReward + "_" + _listComponent.Count + "(" + compData.Item.ID + ")";
		uIComponent.RefreshData(compData, (GameObject gameobj) =>
		{
			CommonUI.ShowCommonItemTips(compData.Proto, null, TipsType.RewardGet);
		});
		_listComponent.Add(uIComponent);
		return uIComponent;
	}
}
