using System;
using System.Collections.Generic;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UICtrl_dispatchEntry : MonoBehaviour
{
	public UIPanel uiPanel;

	public Transform uiTrans_addTo;

	private List<UIComponent_dispatch> _listComponent = new List<UIComponent_dispatch>();

	public void ResetPanelPosition()
	{
		UIPanel component = GetComponent<UIPanel>();
		if (component != null)
		{
			GLMisc.ResetDraggablePanelPosition_hori(component);
		}
	}

	public void RefreshData(List<CompDispatch> listEntry, Action<CompDispatch> click)
	{
		ClearComponent();
		UpdateUI(listEntry, click);
		PlayAnim();
	}

	public void ClearComponent()
	{
		for (int i = 0; i < _listComponent.Count; i++)
		{
			GLMisc.ReleaseUIComponent(_listComponent.get_Item(i));
		}
		_listComponent.Clear();
	}

	private void UpdateUI(List<CompDispatch> listEntry, Action<CompDispatch> click)
	{
		if (listEntry != null && listEntry.Count != 0)
		{
			for (int i = 0; i < listEntry.Count; i++)
			{
				CreateComponent(listEntry.get_Item(i), click);
			}
		}
	}

	private void CreateComponent(CompDispatch dispatchData, Action<CompDispatch> click)
	{
		if (!dispatchData.Valid())
		{
			return;
		}
		UIComponent_dispatch uIComponent = GLMisc.GetUIComponent<UIComponent_dispatch>(Name_UIComponent.UIComponent_dispatch, uiTrans_addTo);
		if (!(uIComponent == null))
		{
			if (dispatchData.DispatchCharacter != null)
			{
				uIComponent.name = Name_UIComponent.UIComponent_dispatch + "_chip";
			}
			uIComponent.RefreshData(dispatchData, click);
			uIComponent.PlayHide();
			_listComponent.Add(uIComponent);
		}
	}

	private void PlayAnim()
	{
		for (int i = 0; i < _listComponent.Count; i++)
		{
			int idx = i;
			GameTimer.Create((float)idx * 0.1f + 0.2f, null, () =>
			{
				if (_listComponent.get_Item(idx) != null)
				{
					_listComponent.get_Item(idx).PlayShow();
				}
			});
		}
	}
}
