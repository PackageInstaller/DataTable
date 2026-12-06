using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UI_TargetGet : UIBase
{
	[Header("成就")]
	public Transform trans_achieve;

	public UILabel label_name;

	public UIController uictrl_rare;

	private List<TaskData> _showTaskDataList = new List<TaskData>();

	private TaskData _lastShowTaskData;

	private bool _isShowing;

	public override void Init()
	{
		base.Init();
	}

	public override void Term()
	{
		base.Term();
	}

	public override void ParseOptions(string[] options)
	{
		base.ParseOptions(options);
		if (options == null)
		{
			return;
		}
		for (int i = 0; i < options.Length; i++)
		{
			if (!string.IsNullOrEmpty(options[i]) && int.TryParse(options[i], out var result))
			{
				TaskData taskData = DataMisc.GetTaskData(result);
				_showTaskDataList.Add(taskData);
			}
		}
	}

	public override void ShowUIContent()
	{
		base.ShowUIContent();
		TryPushItem();
	}

	private void TryPushItem()
	{
		if (_showTaskDataList.Count == 0)
		{
			closeMe();
		}
		else if (!_isShowing)
		{
			_isShowing = true;
			TaskData taskData = _showTaskDataList.get_Item(0);
			_showTaskDataList.RemoveAt(0);
			if (taskData.taskType == 21)
			{
				_lastShowTaskData = taskData;
				PushAchieveItem(taskData);
			}
			else
			{
				TryPushItem();
			}
		}
	}

	private void PushAchieveItem(TaskData taskData)
	{
		GameData_TaskAchieve data = Singleton<DataHub>.Get().GetData<GameData_TaskAchieve>(taskData.TaskId);
		uictrl_rare.Switch(data.rare - 1);
		GLMisc.SetText(label_name, taskData.name);
		string animation = "TargetGet_Push";
		if (trans_achieve != null)
		{
			Animation component = trans_achieve.GetComponent<Animation>();
			if (component != null)
			{
				component.Stop();
				component.Play(animation);
			}
		}
	}

	public void CallBack_AnimEndEvent()
	{
		_isShowing = false;
		TryPushItem();
	}

	public void CallBack_ClickJump()
	{
	}

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}
}
