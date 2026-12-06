using System.Collections.Generic;
using GameLogic.Data;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UICtrl_ActivityGachaList : MonoBehaviour
{
	public Transform uiTrans_addTo;

	public UIPanel uiPanel;

	public UIGrid uiGrid;

	private List<UIComponent_GachaItem> _listComponent = new List<UIComponent_GachaItem>();

	public void ClearComponent()
	{
		for (int i = 0; i < _listComponent.Count; i++)
		{
			GLMisc.ReleaseUIComponent(_listComponent.get_Item(i));
		}
		_listComponent.Clear();
		GLMisc.ResetDraggablePanelPosition_hori(uiPanel);
	}

	public void RefreshData(List<(GameData_ActivityGachaItem, int)> listItem)
	{
		ClearComponent();
		UpdateUI(listItem);
	}

	public void PlayGachaAnim()
	{
		if (_listComponent != null)
		{
			for (int i = 0; i < _listComponent.Count; i++)
			{
				_listComponent.get_Item(i).StartGacha();
			}
		}
	}

	private void UpdateUI(List<(GameData_ActivityGachaItem, int)> listItem)
	{
		for (int i = 0; i < listItem.Count; i++)
		{
			if (listItem.get_Item(i).Item1 != null)
			{
				CreateComponent(listItem.get_Item(i));
			}
		}
		uiGrid.Reposition();
	}

	private void CreateComponent((GameData_ActivityGachaItem, int) gachaItem)
	{
		if (gachaItem.Item1 == null)
		{
			return;
		}
		UIComponent_GachaItem uIComponent = GLMisc.GetUIComponent<UIComponent_GachaItem>(Name_UIComponent.UIComponent_GachaItem, uiTrans_addTo);
		if (!(uIComponent == null))
		{
			uIComponent.RefreshData(gachaItem.Item1, gachaItem.Item2, (int citemId) =>
			{
				CommonUI.ShowItemTips(citemId);
			});
			_listComponent.Add(uIComponent);
		}
	}
}
