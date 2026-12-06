using System.Collections.Generic;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UICtrl_rewardList : MonoBehaviour
{
	public Transform uiTrans_addTo;

	public UIPanel uiPanel;

	public UIGrid uiGrid;

	private List<UIComponent_RewardItem> _listComponent = new List<UIComponent_RewardItem>();

	public void ClearComponent()
	{
		for (int i = 0; i < _listComponent.Count; i++)
		{
			GLMisc.ReleaseUIComponent(_listComponent.get_Item(i));
		}
		_listComponent.Clear();
	}

	public void RefreshData(List<VectItemInt> listCommonItem, List<VectItemInt> listFirstItem = null, List<VectItemInt> listExtraItem = null)
	{
		ClearComponent();
		UpdateUI(listCommonItem, listFirstItem, listExtraItem);
	}

	private void UpdateUI(List<VectItemInt> listCommonItem, List<VectItemInt> listFirstItem, List<VectItemInt> listExtraItem)
	{
		if (listCommonItem != null)
		{
			for (int i = 0; i < listCommonItem.Count; i++)
			{
				if (listCommonItem.get_Item(i) != null)
				{
					CreateComponent(listCommonItem.get_Item(i), EnumRewarType.Common);
				}
			}
		}
		if (listFirstItem != null)
		{
			for (int j = 0; j < listFirstItem.Count; j++)
			{
				if (listFirstItem.get_Item(j) != null)
				{
					CreateComponent(listFirstItem.get_Item(j), EnumRewarType.First);
				}
			}
		}
		if (listExtraItem != null)
		{
			for (int k = 0; k < listExtraItem.Count; k++)
			{
				if (listExtraItem.get_Item(k) != null)
				{
					CreateComponent(listExtraItem.get_Item(k), EnumRewarType.Extra);
				}
			}
		}
		uiGrid.Reposition();
	}

	private void CreateComponent(VectItemInt compData, EnumRewarType type)
	{
		if (compData == null || compData.item == null)
		{
			return;
		}
		UIComponent_RewardItem uIComponent = GLMisc.GetUIComponent<UIComponent_RewardItem>(Name_UIComponent.UIComponent_RewardItem, uiTrans_addTo);
		if (!(uIComponent == null))
		{
			uIComponent.gameObject.name = Name_UIComponent.UIComponent_levelReward + "_" + _listComponent.Count + "(" + compData.item.ID + ")";
			uIComponent.RefreshData(compData.item, compData.count, () =>
			{
				CommonUI.ShowCommonItemTips(compData.item);
			});
			_listComponent.Add(uIComponent);
		}
	}
}
