using System;
using System.Collections.Generic;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UICtrl_dispatchTeamSelect : MonoBehaviour
{
	public Transform uiTrans_addTo;

	public UIPanel uiPanel;

	public UIGrid uiGrid;

	private List<UIComponent_buddySquare> _listComponent = new List<UIComponent_buddySquare>();

	public void ClearComponent()
	{
		for (int i = 0; i < _listComponent.Count; i++)
		{
			GLMisc.ReleaseUIComponent(_listComponent.get_Item(i));
		}
		_listComponent.Clear();
	}

	public void RefreshData(List<Buddy> listBuddy, Action<Buddy> click)
	{
		ClearComponent();
		UpdateUI(listBuddy, click);
		uiGrid.Reposition();
	}

	public void RefreshSelect(List<Buddy> select)
	{
		if (select == null)
		{
			return;
		}
		for (int i = 0; i < _listComponent.Count; i++)
		{
			bool flag = false;
			for (int j = 0; j < select.Count; j++)
			{
				if (_listComponent.get_Item(i).Buddy != null && select.get_Item(j) != null && _listComponent.get_Item(i).Buddy.ID == select.get_Item(j).ID)
				{
					flag = true;
					break;
				}
			}
			_listComponent.get_Item(i).RefreshSelect(flag);
		}
	}

	private void UpdateUI(List<Buddy> listBuddy, Action<Buddy> click)
	{
		if (listBuddy == null)
		{
			return;
		}
		for (int i = 0; i < listBuddy.Count; i++)
		{
			if (listBuddy.get_Item(i) != null)
			{
				CreateComponent(listBuddy.get_Item(i), click);
			}
		}
	}

	private void CreateComponent(Buddy buddy, Action<Buddy> click)
	{
		if (buddy != null)
		{
			UIComponent_buddySquare uIComponent = GLMisc.GetUIComponent<UIComponent_buddySquare>(Name_UIComponent.UIComponent_buddySquare, uiTrans_addTo);
			if (!(uIComponent == null))
			{
				uIComponent.gameObject.name = Name_UIComponent.UIComponent_buddySquare + "_" + _listComponent.Count;
				uIComponent.RefreshData(buddy, click);
				_listComponent.Add(uIComponent);
			}
		}
	}
}
