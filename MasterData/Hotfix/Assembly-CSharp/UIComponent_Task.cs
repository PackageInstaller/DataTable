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

public class UIComponent_Task : UIComponentBase
{
	private static readonly int MAX_NODE_NUM = 4;

	private string _gotoPath;

	private TaskData _taskData;

	public UIWidget uiWidget;

	public GameObject[] arrObj_node = new GameObject[MAX_NODE_NUM];

	public UILabel uiLabel_taskName;

	public UILabel uiLabel_taskName2;

	public UILabel uiLabel_taskProg;

	public UILabel uiLabel_taskProg2;

	public UI2DSprite uiSprite_taskProg;

	public UI2DSprite uiSprite_taskProg2;

	public GameObject uiObj_itemList;

	public GameObject uiObj_itemNode;

	public UILabel uiLabel_itemNodeNum;

	public GameObject uiObj_itemNodeMask;

	[Header("切页一显示")]
	public GameObject uiObj_page1Node;

	public GameObject uiObj_dayNode;

	public GameObject uiObj_sevenItems;

	public GameObject uiObj_acBg;

	public UIComponent_item UIComponentItem;

	public GameObject uiObj_weekNode;

	[Header("切页二显示")]
	public GameObject uiObj_page2Node;

	public Transform trans_item;

	[Header("进度条")]
	public GameObject uiObj_prog;

	public GameObject uiObj_prog1;

	[Header("未达成条件")]
	public UILabel uiLabel_unreached;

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
		UILabel uILabel = uiLabel_taskName2;
		string text = (uiLabel_taskName.text = taskData.name);
		uILabel.text = text;
		List<Vector4> showItemsByString = DataMisc.GetShowItemsByString(taskData.rewardShow);
		if (showItemsByString.Count != 0)
		{
			GLMisc.HideAllChild(uiObj_itemList.transform);
			List<Vector4> list = showItemsByString;
			for (int i = 0; i < list.Count; i++)
			{
				Transform childWithClone = GLMisc.GetChildWithClone(uiObj_itemList.transform, i.ToString(), trans_item);
				UIWidget[] componentsInChildren = childWithClone.GetComponentsInChildren<UIWidget>();
				for (int j = 0; j < componentsInChildren.Length; j++)
				{
					componentsInChildren[j].depth += 100;
				}
				GameData_Item gameDataItem = Singleton<DataHub>.Get().GetData<GameData_Item>((int)list.get_Item(i).x);
				childWithClone.GetComponent<UIComponent_RewardItem>().RefreshData(gameDataItem, (int)list.get_Item(i).y, () =>
				{
					CommonUI.ShowCommonItemTips(gameDataItem);
				});
			}
		}
		if (taskData.taskType == 25 || taskData.taskType == 31)
		{
			GLMisc.SetActive(uiObj_page1Node, in_enable: false);
			GLMisc.SetActive(uiObj_page2Node, in_enable: true);
		}
		else if (taskData.taskType == 11 || taskData.taskType == 12)
		{
			GLMisc.SetActive(uiObj_page1Node, in_enable: true);
			GLMisc.SetActive(uiObj_page2Node, in_enable: false);
			GLMisc.SetActive(UIComponentItem, in_enable: false);
			GLMisc.SetActive(uiObj_dayNode, taskData.taskType == 11);
			GLMisc.SetActive(uiObj_weekNode, taskData.taskType == 12);
		}
		SetTipLabel(taskData);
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

	private void SetReward(int inId, int inNum)
	{
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(inId);
		if (data != null)
		{
			UIComponentItem.RefreshData(data, (GameObject obj) =>
			{
				CommonUI.ShowCommonItemTips(data);
			});
			UIComponentItem.RefreshCount(inNum);
		}
	}

	private void SetTipLabel(TaskData taskData)
	{
		if (taskData != null)
		{
			if (taskData.taskType == 25 || taskData.taskType == 31)
			{
				GLMisc.SetActive(uiObj_itemList, in_enable: true);
				GLMisc.SetActive(uiObj_itemNode, in_enable: false);
			}
			else
			{
				GLMisc.SetActive(uiObj_itemList, in_enable: false);
				GLMisc.SetActive(uiObj_itemNode, in_enable: true);
				uiLabel_itemNodeNum.text = "+" + taskData.ext2;
			}
		}
	}

	private void SetPropNum(TaskData taskData)
	{
		if (taskData != null)
		{
			if (taskData.ShowStatus == 0)
			{
				SetTaskNode(3);
				UILabel uILabel = uiLabel_taskName2;
				string text = (uiLabel_taskName.text = Localization.Get("CS_AutoExportText200"));
				uILabel.text = text;
			}
			else if (taskData.ShowStatus == 2)
			{
				uiLabel_taskProg.text = GLMisc.GetTaskProgressText(taskData);
				uiLabel_taskProg2.text = "(" + GLMisc.GetTaskProgressText(taskData) + ")";
				UI2DSprite uI2DSprite = uiSprite_taskProg2;
				float fillAmount = (uiSprite_taskProg.fillAmount = taskData.Prog);
				uI2DSprite.fillAmount = fillAmount;
				SetTaskNode(0);
			}
			else if (taskData.ShowStatus == 1)
			{
				uiLabel_taskProg.text = GLMisc.GetTaskProgressText(taskData);
				uiLabel_taskProg2.text = "(" + GLMisc.GetTaskProgressText(taskData) + ")";
				UI2DSprite uI2DSprite2 = uiSprite_taskProg2;
				float fillAmount = (uiSprite_taskProg.fillAmount = 1f);
				uI2DSprite2.fillAmount = fillAmount;
				SetTaskNode(1);
			}
			else if (taskData.ShowStatus == 3)
			{
				uiLabel_taskProg.text = GLMisc.GetTaskProgressText(taskData);
				uiLabel_taskProg2.text = "(" + GLMisc.GetTaskProgressText(taskData) + ")";
				UI2DSprite uI2DSprite3 = uiSprite_taskProg2;
				float fillAmount = (uiSprite_taskProg.fillAmount = 1f);
				uI2DSprite3.fillAmount = fillAmount;
				SetTaskNode(2);
			}
		}
	}

	private void SetTaskNode(int index)
	{
		for (int i = 0; i < MAX_NODE_NUM; i++)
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
		GLMisc.SetActive(uiObj_prog, in_enable: true);
		GLMisc.SetActive(uiObj_prog1, in_enable: true);
		if (index == 3)
		{
			GLMisc.SetActive(uiObj_prog, in_enable: false);
			GLMisc.SetActive(uiObj_prog1, in_enable: false);
		}
	}
}
