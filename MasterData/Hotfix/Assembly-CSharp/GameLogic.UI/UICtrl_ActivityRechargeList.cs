using System.Collections.Generic;
using GameLogic.Data;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UICtrl_ActivityRechargeList : MonoBehaviour
{
	private static readonly float SHOW_ANIM_INTERVAL = 0.1f;

	public UIPanel uiPanel;

	public Transform uiTrans_addTo;

	public UIGrid uiGrid;

	private List<UIComponent_activityRecharge> _listTask = new List<UIComponent_activityRecharge>();

	public void ResetPanelPosition()
	{
		GLMisc.ResetDraggablePanelPosition_vert(uiPanel);
	}

	public void ClearComponent()
	{
		for (int i = 0; i < _listTask.Count; i++)
		{
			GLMisc.ReleaseUIComponent(_listTask.get_Item(i));
		}
		_listTask.Clear();
	}

	public void RefreshData(List<GameData_ActivityShopPayExt> listStage, List<int> listState, int prog)
	{
		ResetPanelPosition();
		ClearComponent();
		if (listStage != null && listStage.Count != 0 && listState != null)
		{
			for (int i = 0; i < listStage.Count; i++)
			{
				CreateComponent(i, listStage.get_Item(i), (i < listState.Count) ? listState.get_Item(i) : 0, prog);
			}
			uiGrid.Reposition();
			PlayShowAnim();
		}
	}

	public void PlayShowAnim()
	{
		for (int i = 0; i < _listTask.Count; i++)
		{
			_listTask.get_Item(i).Hide();
		}
		GameTimer.Create(0.05f, null, () =>
		{
			if (uiGrid != null && _listTask != null)
			{
				uiGrid.Reposition();
				for (int j = 0; j < _listTask.Count; j++)
				{
					_listTask.get_Item(j).Play((float)j * SHOW_ANIM_INTERVAL);
				}
			}
		});
	}

	private void CreateComponent(int index, GameData_ActivityShopPayExt stage, int state, int prog)
	{
		if (stage != null)
		{
			UIComponent_activityRecharge uIComponent = GLMisc.GetUIComponent<UIComponent_activityRecharge>(Name_UIComponent.UIComponent_activityRecharge, uiTrans_addTo);
			if (!(uIComponent == null))
			{
				uIComponent.RefreshData(index, stage, state, prog);
				uIComponent.Hide();
				_listTask.Add(uIComponent);
			}
		}
	}
}
