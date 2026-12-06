using System.Collections.Generic;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UICtrl_ActivityComsumeList : MonoBehaviour
{
	private static readonly float SHOW_ANIM_INTERVAL = 0.1f;

	public UIPanel uiPanel;

	public Transform uiTrans_addTo;

	public UIGrid uiGrid;

	private List<UIComponent_taskConsume> _listTask = new List<UIComponent_taskConsume>();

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

	public void RefreshData(List<TaskData> listTask)
	{
		ResetPanelPosition();
		ClearComponent();
		if (listTask == null || listTask.Count == 0)
		{
			return;
		}
		listTask.Sort((TaskData x, TaskData y) =>
		{
			if (x.Status != y.Status)
			{
				if (x.Status == 10)
				{
					return -1;
				}
				if (y.Status == 10)
				{
					return 1;
				}
				return x.Status - y.Status;
			}
			return x.TaskId - y.TaskId;
		});
		for (int num = 0; num < listTask.Count; num++)
		{
			CreateComponent(listTask.get_Item(num));
		}
		uiGrid.Reposition();
		PlayShowAnim();
	}

	public void RefreshData(TaskData taskData)
	{
		for (int i = 0; i < _listTask.Count; i++)
		{
			if (_listTask.get_Item(i).TaskData.TaskId == taskData.TaskId)
			{
				_listTask.get_Item(i).RefreshData(taskData);
				break;
			}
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

	private void CreateComponent(TaskData taskData)
	{
		if (taskData != null)
		{
			UIComponent_taskConsume uIComponent = GLMisc.GetUIComponent<UIComponent_taskConsume>(Name_UIComponent.UIComponent_taskConsume, uiTrans_addTo);
			if (!(uIComponent == null))
			{
				uIComponent.RefreshData(taskData);
				uIComponent.Hide();
				_listTask.Add(uIComponent);
			}
		}
	}
}
