using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class MainLineTaskPage : MonoBehaviour
{
	public DList_TaskList DListTaskList;

	public UIPanel scroll_stage;

	public Transform trans_stageGrid;

	public Transform trans_stageBtn;

	public Transform trans_stageReward;

	public Transform[] btn_rewardStatus;

	private int _curStage = 1;

	public Ctrl_Task.MainLineTaskData MainLine => MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Task>().MainLine;

	public void Reset()
	{
		_curStage = MainLine.GetUnlockStage();
	}

	public void Refresh()
	{
		RefreshStageBtns();
		List<TaskData> taskDatas = MainLine.GetTaskDatas(_curStage);
		DListTaskList.SetTaskData(taskDatas);
		DListTaskList.InitList();
		List<CommonReward> rewards = MainLine.GetRewards(_curStage);
		UIComponent_RewardItem[] componentsInChildren = trans_stageReward.GetComponentsInChildren<UIComponent_RewardItem>(includeInactive: true);
		for (int i = 0; i < rewards.Count; i++)
		{
			GameData_Item gamedata_item = Singleton<DataHub>.Get().GetData<GameData_Item>(rewards.get_Item(i).itemId);
			if (i < componentsInChildren.Length)
			{
				GLMisc.SetActive(componentsInChildren[i], in_enable: true);
				componentsInChildren[i].RefreshData(gamedata_item, rewards.get_Item(i).count, () =>
				{
					CommonUI.ShowCommonItemTips(gamedata_item);
				});
			}
			else
			{
				GLMisc.GetUIComponent<UIComponent_RewardItem>(Name_UIComponent.UIComponent_RewardItem, trans_stageReward).RefreshData(gamedata_item, rewards.get_Item(i).count, () =>
				{
					CommonUI.ShowCommonItemTips(gamedata_item);
				});
			}
		}
		for (int num = rewards.Count; num < componentsInChildren.Length; num++)
		{
			GLMisc.SetActive(componentsInChildren[num], in_enable: false);
		}
		trans_stageReward.gameObject.SafeAddComponent<UIGrid>().Reposition();
		MainLine.GetUnlockStage();
		Ctrl_Task.MainLineTaskStageData stageData = MainLine.GetStageData(_curStage);
		GLMisc.SetActive(btn_rewardStatus[0], !stageData.Rewarded && !stageData.IsAllCompleted());
		GLMisc.SetActive(btn_rewardStatus[1], !stageData.Rewarded && stageData.IsAllCompleted());
		GLMisc.SetActive(btn_rewardStatus[2], stageData.Rewarded);
		float cellWidth = trans_stageGrid.gameObject.SafeAddComponent<UIGrid>().cellWidth;
		float num2 = 0f;
		int num3 = 8;
		if (_curStage >= num3)
		{
			num2 = ((_curStage != MainLine.stageDataDic.Count) ? ((float)(-(_curStage - (num3 - 1))) * cellWidth) : ((float)(-(_curStage - num3)) * cellWidth));
		}
		float num4 = (float)(-(_curStage - 1)) * cellWidth;
		if (scroll_stage.transform.localPosition.x > num2)
		{
			SpringPanel.Stop(scroll_stage.gameObject);
			SpringPanel.Begin(scroll_stage.gameObject, new Vector3(num2, scroll_stage.transform.localPosition.y, scroll_stage.transform.localPosition.z), 8f);
		}
		else if (scroll_stage.transform.localPosition.x < num4)
		{
			SpringPanel.Stop(scroll_stage.gameObject);
			SpringPanel.Begin(scroll_stage.gameObject, new Vector3(num4, scroll_stage.transform.localPosition.y, scroll_stage.transform.localPosition.z), 8f);
		}
		RefreshAllGetBtn();
	}

	private void RefreshStageBtns()
	{
		int unlockStage = MainLine.GetUnlockStage();
		GLMisc.HideAllChild(trans_stageGrid);
		for (int i = 0; i < unlockStage; i++)
		{
			int stage = i + 1;
			Ctrl_Task.MainLineTaskStageData mainLineTaskStageData = MainLine.stageDataDic.get_Item(stage);
			Transform childWithClone = GLMisc.GetChildWithClone(trans_stageGrid, i.ToString(), trans_stageBtn);
			UIController component = childWithClone.GetComponent<UIController>();
			if (component != null)
			{
				component.Switch(mainLineTaskStageData.Rewarded ? 1 : 0);
			}
			GLMisc.SetActive(childWithClone, "Select", _curStage == stage);
			GLMisc.SetActive(childWithClone, "Unselect", _curStage != stage);
			GLMisc.SetText(childWithClone, "Select/label_name", mainLineTaskStageData.CsvData.des);
			GLMisc.SetText(childWithClone, "Unselect/label_name", mainLineTaskStageData.CsvData.des);
			GLMisc.AddButtonListener(childWithClone, () =>
			{
				ChangeStage(stage);
			});
		}
		trans_stageGrid.gameObject.SafeAddComponent<UIGrid>().Reposition();
	}

	private void RefreshAllGetBtn()
	{
		UI_Task uI = MonoSingleton<UIMgr>.Get().GetUI<UI_Task>(Name_UI.UI_Task);
		if (uI != null)
		{
			uI.RefreshGetBtnState();
		}
	}

	private void ChangeStage(int targetStage)
	{
		if (targetStage != _curStage)
		{
			if (MainLine.GetUnlockStage() < targetStage)
			{
				TipLocked();
				return;
			}
			_curStage = targetStage;
			Refresh();
		}
	}

	private void TipLocked()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
		{
			Localization.Get("UI_Task_Tip2"),
			string.Empty
		});
	}

	public void CB_ClickLeftStage()
	{
		int num = _curStage - 1;
		if (num >= 1)
		{
			ChangeStage(num);
		}
	}

	public void CB_ClickRightStage()
	{
		int num = _curStage + 1;
		if (num <= MainLine.stageDataDic.Count)
		{
			ChangeStage(num);
		}
	}

	public void CB_GetStageReward()
	{
		MainLine.GetStageReward(_curStage);
	}

	public bool HasRewradCanGet()
	{
		if (_curStage != MainLine.GetUnlockStage())
		{
			return false;
		}
		return MainLine.HasRewradCanGet();
	}
}
