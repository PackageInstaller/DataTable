using System.Collections.Generic;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UICtrl_ActivityTaskList : MonoBehaviour
{
	private static readonly float SHOW_ANIM_INTERVAL = 0.1f;

	public UIPanel uiPanel;

	public Transform uiTrans_addTo;

	public UIGrid uiGrid;

	private List<UIComponent_ActivityTask> _listTask = new List<UIComponent_ActivityTask>();

	private List<UIComponent_ActivityDailyTaskSup> _listActDailyTask = new List<UIComponent_ActivityDailyTaskSup>();

	private List<UIComponent_ActivityAchievementSup> _listActAchievement = new List<UIComponent_ActivityAchievementSup>();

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
		for (int j = 0; j < _listActDailyTask.Count; j++)
		{
			GLMisc.ReleaseUIComponent(_listActDailyTask.get_Item(j));
		}
		_listActDailyTask.Clear();
		for (int k = 0; k < _listActAchievement.Count; k++)
		{
			GLMisc.ReleaseUIComponent(_listActAchievement.get_Item(k));
		}
		_listActAchievement.Clear();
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

	public void RefreshActDailyTaskData(List<TaskData> listTask)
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
			CreateActDailyTaskComponent(listTask.get_Item(num));
		}
		uiGrid.Reposition();
		PlayActDailyTaskShowAnim();
	}

	public void RefreshActAchievementData(List<TaskData> listTask)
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
			CreateActAchievementComponent(listTask.get_Item(num));
		}
		uiGrid.Reposition();
		PlayActAchievementShowAnim();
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

	public void PlayActAchievementShowAnim()
	{
		for (int i = 0; i < _listActAchievement.Count; i++)
		{
			_listActAchievement.get_Item(i).Hide();
		}
		GameTimer.Create(0.05f, null, () =>
		{
			if (uiGrid != null && _listActAchievement != null)
			{
				uiGrid.Reposition();
				for (int j = 0; j < _listActAchievement.Count; j++)
				{
					_listActAchievement.get_Item(j).Play((float)j * SHOW_ANIM_INTERVAL);
				}
			}
		});
	}

	public void PlayActDailyTaskShowAnim()
	{
		for (int i = 0; i < _listActDailyTask.Count; i++)
		{
			_listActDailyTask.get_Item(i).Hide();
		}
		GameTimer.Create(0.05f, null, () =>
		{
			if (uiGrid != null && _listActDailyTask != null)
			{
				uiGrid.Reposition();
				for (int j = 0; j < _listActDailyTask.Count; j++)
				{
					_listActDailyTask.get_Item(j).Play((float)j * SHOW_ANIM_INTERVAL);
				}
			}
		});
	}

	private void CreateComponent(TaskData taskData)
	{
		if (taskData != null)
		{
			UIComponent_ActivityTask uIComponent = GLMisc.GetUIComponent<UIComponent_ActivityTask>(Name_UIComponent.UIComponent_ActivityTask, uiTrans_addTo);
			if (!(uIComponent == null))
			{
				uIComponent.RefreshData(taskData);
				uIComponent.Hide();
				_listTask.Add(uIComponent);
			}
		}
	}

	private void CreateActDailyTaskComponent(TaskData taskData)
	{
		if (taskData != null)
		{
			UIComponent_ActivityDailyTaskSup uIComponent = GLMisc.GetUIComponent<UIComponent_ActivityDailyTaskSup>(Name_UIComponent.UIComponent_ActivityDailyTaskSup, uiTrans_addTo);
			if (!(uIComponent == null))
			{
				uIComponent.RefreshData(taskData);
				uIComponent.Hide();
				_listActDailyTask.Add(uIComponent);
			}
		}
	}

	private void CreateActAchievementComponent(TaskData taskData)
	{
		if (taskData != null)
		{
			UIComponent_ActivityAchievementSup uIComponent = GLMisc.GetUIComponent<UIComponent_ActivityAchievementSup>(Name_UIComponent.UIComponent_ActivityAchievementSup, uiTrans_addTo);
			if (!(uIComponent == null))
			{
				uIComponent.RefreshData(taskData);
				uIComponent.Hide();
				_listActAchievement.Add(uIComponent);
			}
		}
	}
}
