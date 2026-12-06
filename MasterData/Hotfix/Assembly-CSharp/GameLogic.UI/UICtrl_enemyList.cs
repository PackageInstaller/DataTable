using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UICtrl_enemyList : MonoBehaviour
{
	public UIPanel uiPanel;

	public Transform uiTrans_addTo;

	private List<UIComponent_dungeonInfo> _listComponent = new List<UIComponent_dungeonInfo>();

	public void ResetPanelPosition()
	{
		UIPanel component = GetComponent<UIPanel>();
		if (component != null)
		{
			GLMisc.ResetDraggablePanelPosition_hori(component);
		}
	}

	public void RefreshData(List<GameData_DungeonEnemy> listEnemy, Action<GameData_DungeonEnemy> click)
	{
		ClearComponent();
		UpdateUI(listEnemy, click);
	}

	public void ClearComponent()
	{
		for (int i = 0; i < _listComponent.Count; i++)
		{
			GLMisc.ReleaseUIComponent(_listComponent.get_Item(i));
		}
		_listComponent.Clear();
	}

	public void RefreshSelect(int select)
	{
		for (int i = 0; i < _listComponent.Count; i++)
		{
			_listComponent.get_Item(i).RefreshSelect(select);
		}
	}

	private void UpdateUI(List<GameData_DungeonEnemy> listEnemy, Action<GameData_DungeonEnemy> click)
	{
		if (listEnemy != null && listEnemy.Count != 0)
		{
			for (int i = 0; i < listEnemy.Count; i++)
			{
				CreateComponent(listEnemy.get_Item(i), click);
			}
			Singleton<SignalManager>.Get().Find<Signal_Flush_Dungeon_ShowEnemyInfo>()?.Invoke(listEnemy.get_Item(0));
		}
	}

	private void CreateComponent(GameData_DungeonEnemy enemyData, Action<GameData_DungeonEnemy> click)
	{
		if (enemyData != null)
		{
			UIComponent_dungeonInfo uIComponent = GLMisc.GetUIComponent<UIComponent_dungeonInfo>(Name_UIComponent.UIComponent_dungeonInfo, uiTrans_addTo);
			if (!(uIComponent == null))
			{
				uIComponent.gameObject.name = Name_UIComponent.UIComponent_dungeonInfo + "_" + enemyData.ID;
				uIComponent.RefreshData(enemyData, click);
				_listComponent.Add(uIComponent);
			}
		}
	}
}
