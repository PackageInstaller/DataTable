using System;
using System.Collections.Generic;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UICtrl_dispatchTeam : MonoBehaviour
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

	public void RefreshData(List<Buddy> team, int max, Action<Buddy> click)
	{
		ClearComponent();
		UpdateUI(team, max, click);
	}

	private void UpdateUI(List<Buddy> team, int max, Action<Buddy> click)
	{
		if (team == null)
		{
			return;
		}
		for (int i = 0; i < max; i++)
		{
			if (i < team.Count)
			{
				CreateComponent(team.get_Item(i), click);
			}
			else
			{
				CreateComponent(null, click);
			}
		}
		uiGrid.Reposition();
	}

	private void CreateComponent(Buddy buddy, Action<Buddy> click)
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
