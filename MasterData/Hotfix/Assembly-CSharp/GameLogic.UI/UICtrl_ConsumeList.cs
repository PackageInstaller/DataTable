using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UICtrl_ConsumeList : MonoBehaviour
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

	public void RefreshData(List<VecInt2> listCommonItem)
	{
		ClearComponent();
		UpdateUI(listCommonItem);
	}

	private void UpdateUI(List<VecInt2> listCommonItem)
	{
		if (listCommonItem != null)
		{
			for (int i = 0; i < listCommonItem.Count; i++)
			{
				if (listCommonItem.get_Item(i).x != 0 && listCommonItem.get_Item(i).y != 0)
				{
					CreateComponent(listCommonItem.get_Item(i));
				}
			}
		}
		uiGrid.Reposition();
	}

	private void CreateComponent(VecInt2 data)
	{
		UIComponent_item uIComponent = GLMisc.GetUIComponent<UIComponent_item>(Name_UIComponent.UIComponent_item, uiTrans_addTo);
		if (uIComponent == null)
		{
			return;
		}
		GameData_Item itemData = Singleton<DataHub>.Get().GetData<GameData_Item>(data.x);
		if (itemData != null)
		{
			uIComponent.gameObject.name = Name_UIComponent.UIComponent_item + "_" + _listComponent.Count + "(" + data.x + ")";
			int itemNumber = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(data.x);
			string empty = string.Empty;
			empty = ((itemNumber >= data.y) ? (itemNumber + "/" + data.y) : ("[FF0000]" + itemNumber + "[-]/" + data.y));
			uIComponent.RefreshData(itemData, (GameObject obj) =>
			{
				CommonUI.ShowCommonItemTips(itemData);
			});
			GLMisc.SetColor(uIComponent.uiLabel_overlap, Color.white);
			uIComponent.RefreshCount(empty);
			uIComponent.SetOffset(enabled: true);
			_listComponent.Add(uIComponent);
		}
	}
}
