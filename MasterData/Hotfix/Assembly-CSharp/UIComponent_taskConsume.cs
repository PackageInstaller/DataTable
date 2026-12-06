using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIComponent_taskConsume : UIComponentBase
{
	private static readonly int MAX_NODE_NUM = 3;

	private string _gotoPath;

	private TaskData _taskData;

	public UIWidget uiWidget;

	public GameObject[] arrObj_node = new GameObject[MAX_NODE_NUM];

	public UI2DSprite uiSprite_item;

	public UILabel uiLabel_taskProg;

	public UIGrid grid_reward;

	public TaskData TaskData => _taskData;

	public override void Reset()
	{
	}

	public override void DoClick()
	{
		base.DoClick();
	}

	public void CB_ClickGotReward()
	{
		if (TaskData != null && TaskData.TaskId != 0)
		{
			Singleton<SignalManager>.Get().Find<Signal_Task_GotTaskReward>()?.Invoke(TaskData.TaskId);
		}
	}

	public void CB_ClickGoto()
	{
		if (!string.IsNullOrEmpty(_gotoPath))
		{
			HelperGotoUI.Go(_gotoPath);
		}
	}

	public void RefreshData(TaskData taskData)
	{
		_taskData = taskData;
		if (taskData == null)
		{
			return;
		}
		_gotoPath = taskData.gotoUI;
		string[] array = taskData.goal.Split(';');
		if (array.Length >= 3)
		{
			int.TryParse(array[1], out var result);
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(result);
			if (data != null)
			{
				uiSprite_item.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(data.icon);
			}
		}
		List<VecInt2> list = GLMisc.ParseMultiVec2FromStr_noCache(taskData.rewardShow);
		GLMisc.ReleaseChildItems(grid_reward.transform);
		for (int i = 0; i < list.Count; i++)
		{
			int x = list.get_Item(i).x;
			GameData_Item data2 = Singleton<DataHub>.Get().GetData<GameData_Item>(x);
			if (data2 == null)
			{
				continue;
			}
			UIComponent_RewardItem uIComponent = GLMisc.GetUIComponent<UIComponent_RewardItem>(Name_UIComponent.UIComponent_RewardItem, grid_reward.transform);
			if (uIComponent != null)
			{
				uIComponent.RefreshData(data2, list.get_Item(i).y, () =>
				{
					CommonUI.ShowCommonItemTips(data2);
				});
			}
		}
		grid_reward.Reposition();
		SetPropNum(taskData);
	}

	public void Play(float delay)
	{
		TweenAlpha.Begin(uiWidget.gameObject, 0.3f, 1f, delay);
	}

	public void Hide()
	{
		uiWidget.alpha = 0f;
	}

	private void SetPropNum(TaskData taskData)
	{
		if (taskData != null)
		{
			uiLabel_taskProg.text = GLMisc.GetTaskProgressText(taskData);
			if (taskData.Status == -1)
			{
				SetTaskNode(3);
			}
			else if (taskData.Status == 0)
			{
				SetTaskNode(0);
			}
			else if (taskData.Status == 10)
			{
				SetTaskNode(1);
			}
			else if (taskData.Status == 30)
			{
				SetTaskNode(2);
			}
		}
	}

	private void SetTaskNode(int index)
	{
		for (int i = 0; i < arrObj_node.Length; i++)
		{
			if (index == i)
			{
				GLMisc.SetActive(arrObj_node[i], in_enable: true);
			}
			else
			{
				GLMisc.SetActive(arrObj_node[i], in_enable: false);
			}
		}
	}
}
