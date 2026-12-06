using System.Collections.Generic;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UICtrl_EvaluationList : MonoBehaviour
{
	private static readonly float SHOW_ANIM_INTERVAL = 0.1f;

	public UIPanel uiPanel;

	public Transform uiTrans_addTo;

	public UILayoutTable uiLayout;

	public GameObject uiObj_noEvaluate;

	private List<UIComponent_evaluate> _listComp = new List<UIComponent_evaluate>();

	public void ResetPanelPosition()
	{
		GLMisc.ResetDraggablePanelPosition_vert(uiPanel);
	}

	public void ClearComponent()
	{
		for (int i = 0; i < _listComp.Count; i++)
		{
			GLMisc.ReleaseUIComponent(_listComp.get_Item(i));
		}
		_listComp.Clear();
	}

	public void RefreshData(Buddy buddy)
	{
		ClearComponent();
		if (buddy == null)
		{
			return;
		}
		List<GameData_CharacterEvaluate> evaluations = buddy.Archive.GetEvaluations();
		if (evaluations == null || evaluations.Count == 0)
		{
			GLMisc.SetActive(uiObj_noEvaluate, in_enable: true);
			return;
		}
		GLMisc.SetActive(uiObj_noEvaluate, in_enable: false);
		for (int i = 0; i < evaluations.Count; i++)
		{
			CreateComponent(evaluations.get_Item(i));
		}
	}

	public void PlayShowAnim()
	{
		for (int i = 0; i < _listComp.Count; i++)
		{
			_listComp.get_Item(i).Hide();
		}
		GameTimer.Create(0.05f, null, () =>
		{
			if (uiLayout != null && _listComp != null)
			{
				uiLayout.Reposition();
				for (int j = 0; j < _listComp.Count; j++)
				{
					_listComp.get_Item(j).Play((float)j * SHOW_ANIM_INTERVAL);
				}
			}
		});
	}

	private void CreateComponent(GameData_CharacterEvaluate data)
	{
		UIComponent_evaluate uIComponent = GLMisc.GetUIComponent<UIComponent_evaluate>(Name_UIComponent.UIComponent_evaluate, uiTrans_addTo);
		if (!(uIComponent == null))
		{
			uIComponent.RefreshData(data);
			_listComp.Add(uIComponent);
		}
	}
}
