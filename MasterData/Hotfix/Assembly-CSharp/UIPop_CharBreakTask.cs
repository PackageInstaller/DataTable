using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIPop_CharBreakTask : UIBase
{
	public NewCommonLoopScrollList scrollList;

	private int characterId;

	private List<TaskData> taskDataList;

	public override void Init()
	{
		base.Init();
		scrollList.refreshFunc = ListRender;
		Singleton<SignalManager>.Get().Subscribe<Signal_Task__StepComplete>(Callback_Complete);
		Singleton<SignalManager>.Get().Subscribe<Signal_Task__StatusChanged>(CallBack_StatusChanged);
		Singleton<TaskManager>.Get().RefreshTaskData();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Task__StepComplete>(Callback_Complete);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Task__StatusChanged>(CallBack_StatusChanged);
	}

	public override void ParseOptions(string[] options)
	{
		if (options != null && options.Length != 0 && !string.IsNullOrEmpty(options[0]) && int.TryParse(options[0], out var result))
		{
			characterId = result;
			RefreshList();
		}
	}

	private void RefreshList()
	{
		taskDataList = Singleton<TaskManager>.Get().GetTaskListOfTaskType(EnumTaskType.CharacterBreak);
		for (int num = taskDataList.Count - 1; num >= 0; num--)
		{
			List<string> list = taskDataList.get_Item(num).goal.ParseCommonStrFromStr_noCache();
			int result = -1;
			int num2 = 1;
			if (list != null && list.Count > num2)
			{
				int.TryParse(list.get_Item(num2), out result);
			}
			if (characterId != result)
			{
				taskDataList.RemoveAt(num);
			}
		}
		taskDataList.Sort((TaskData a, TaskData b) => (a.Status != 30 != (b.Status != 30)) ? a.Status.CompareTo(b.Status) : a.TaskId.CompareTo(b.TaskId));
		scrollList.RefreshList(taskDataList.Count);
	}

	private void CallBack_StatusChanged(int taskId, int status)
	{
		if (taskDataList == null)
		{
			return;
		}
		foreach (TaskData taskData in taskDataList)
		{
			if (taskData.TaskId == taskId)
			{
				RefreshList();
				break;
			}
		}
	}

	private void Callback_Complete(int taskId)
	{
		RefreshList();
	}

	private void ListRender(int index, Transform trans)
	{
		UIComponent_BreakReward component = trans.GetComponent<UIComponent_BreakReward>();
		if (component != null && taskDataList != null && taskDataList.Count > index)
		{
			component.SetData(taskDataList.get_Item(index));
		}
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	protected override void setupDelegateCmd()
	{
	}
}
