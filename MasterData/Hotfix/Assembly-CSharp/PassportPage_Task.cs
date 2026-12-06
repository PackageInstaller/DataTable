using System;
using System.Collections.Generic;
using Framework.Helper;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class PassportPage_Task : MonoBehaviour
{
	public DEffect_Toggle dEffect_Toggle_Task;

	public NewCommonLoopScrollList loopScrollList;

	private List<GameData_PassportTask> _showTasks = new List<GameData_PassportTask>();

	private int _page;

	private Ctrl_Passport ctrl_Passport;

	public void Show()
	{
		GLMisc.SetActive(transform, in_enable: true);
	}

	public void Hide()
	{
		GLMisc.SetActive(transform, in_enable: false);
	}

	public void RefreshList(List<GameData_PassportTask> allTasks)
	{
		_showTasks = allTasks;
		ctrl_Passport = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Passport>();
		loopScrollList.refreshFunc = RefreshTaskItem;
		loopScrollList.RefreshList(_showTasks.Count);
	}

	private void RefreshTaskItem(int dataIndex, Transform trans)
	{
		if (dataIndex >= _showTasks.Count)
		{
			return;
		}
		Component_PassportTask component = trans.GetComponent<Component_PassportTask>();
		if (component == null)
		{
			return;
		}
		GameData_PassportTask rewardData = _showTasks.get_Item(dataIndex);
		if (rewardData == null)
		{
			return;
		}
		TaskData taskData = Singleton<TaskManager>.Get().GetTask(rewardData.TaskId);
		if (taskData != null)
		{
			component.RefreshData(rewardData, taskData, () =>
			{
				ctrl_Passport.RP_CompleteTask(rewardData.ID, taskData.TaskId);
			});
		}
	}

	public void SwitchPage(int page, Action action)
	{
		dEffect_Toggle_Task.SwitchTo(page, action);
	}
}
