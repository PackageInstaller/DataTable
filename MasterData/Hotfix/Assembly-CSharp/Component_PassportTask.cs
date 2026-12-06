using System;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class Component_PassportTask : MonoBehaviour
{
	private string _gotoPath;

	private TaskData _taskData;

	public UIController uIController;

	public UILabel label_taskName;

	public UILabel label_prog;

	public UI2DSprite sprite_prog;

	public UILabel label_exp;

	public UILabel lael_limitTime;

	private Action _gotRewardAction;

	public TaskData TaskData => _taskData;

	public void CB_ClickGoto()
	{
		if (!string.IsNullOrEmpty(_gotoPath))
		{
			HelperGotoUI.Go(_gotoPath);
		}
	}

	public void CB_ClickGotReward()
	{
		_gotRewardAction();
	}

	public void RefreshData(GameData_PassportTask passportTask, TaskData taskData, Action gotRewardAction)
	{
		_taskData = taskData;
		_gotRewardAction = gotRewardAction;
		if (taskData != null)
		{
			_gotoPath = taskData.gotoUI;
			GLMisc.SetText(label_taskName, taskData.name);
			GLMisc.SetText(label_exp, "+" + passportTask.Exp);
			SetPropNum(taskData);
		}
	}

	private void SetPropNum(TaskData taskData)
	{
		if (taskData != null)
		{
			if (taskData.Status == 0)
			{
				uIController.Switch(0);
				sprite_prog.fillAmount = taskData.Prog;
			}
			else if (taskData.Status == 10)
			{
				uIController.Switch(1);
				sprite_prog.fillAmount = 1f;
			}
			else if (taskData.Status == 30)
			{
				uIController.Switch(2);
				sprite_prog.fillAmount = 1f;
			}
			label_prog.text = GLMisc.GetTaskProgressText(taskData);
		}
	}
}
