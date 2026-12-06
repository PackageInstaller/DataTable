using System.Collections.Generic;
using GameLogic.Data;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UICtrl_ActivityRewardRecharge : MonoBehaviour
{
	private static readonly float SHOW_ANIM_INTERVAL = 0.1f;

	public UIPanel uiPanel;

	public Transform uiTrans_addTo;

	public UIGrid uiGrid;

	public UI2DSprite uiSprite_more;

	private List<UIComponent_RewardRecharge> _listReward = new List<UIComponent_RewardRecharge>();

	private float _envHeight;

	private void LateUpdate()
	{
		if (uiPanel.height - uiPanel.clipOffset.y < _envHeight)
		{
			uiSprite_more.alpha = 1f;
		}
		else
		{
			uiSprite_more.alpha = 0f;
		}
	}

	public void ResetPanelPosition()
	{
		GLMisc.ResetDraggablePanelPosition_vert(uiPanel);
	}

	public void ClearComponent()
	{
		for (int i = 0; i < _listReward.Count; i++)
		{
			GLMisc.ReleaseUIComponent(_listReward.get_Item(i));
		}
		_listReward.Clear();
		_envHeight = 0f;
	}

	public void RefreshData(List<(GameData_Item item, int count)> listReward)
	{
		ResetPanelPosition();
		ClearComponent();
		if (listReward != null && listReward.Count != 0)
		{
			for (int i = 0; i < listReward.Count; i++)
			{
				CreateComponent(listReward.get_Item(i).Item1, listReward.get_Item(i).Item2);
			}
			uiGrid.Reposition();
			PlayShowAnim();
			_envHeight = NGUIMath.CalculateRelativeWidgetBounds(uiTrans_addTo.transform).size.y;
		}
	}

	public void PlayShowAnim()
	{
		for (int i = 0; i < _listReward.Count; i++)
		{
			_listReward.get_Item(i).Hide();
		}
		GameTimer.Create(0.05f, null, () =>
		{
			if (uiGrid != null && _listReward != null)
			{
				uiGrid.Reposition();
				for (int j = 0; j < _listReward.Count; j++)
				{
					_listReward.get_Item(j).Play((float)j * SHOW_ANIM_INTERVAL);
				}
			}
		});
	}

	private void CreateComponent(GameData_Item rewardData, int count)
	{
		if (rewardData != null)
		{
			UIComponent_RewardRecharge uIComponent = GLMisc.GetUIComponent<UIComponent_RewardRecharge>(Name_UIComponent.UIComponent_RewardRecharge, uiTrans_addTo);
			if (!(uIComponent == null))
			{
				uIComponent.RefreshData(rewardData, count);
				uIComponent.Hide();
				_listReward.Add(uIComponent);
			}
		}
	}
}
