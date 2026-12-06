using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class NewPlayerTaskPage : MonoBehaviour
{
	public int CharacterId = 13;

	public DList_TaskList DListTaskList;

	public UILabel label_pro;

	public UILabel label_leftTime;

	public UIPanel scroll_stage;

	public Transform trans_stageGrid;

	public Transform trans_stageBtn;

	public UINode_NewPlayerStageReward[] stageRewards = new UINode_NewPlayerStageReward[10];

	public Transform btn_leftStage;

	public Transform btn_rightStage;

	private long endTimestampdTime;

	private int _curStage = 1;

	public Ctrl_Task.NewPlayerTaskData NewPlayer => MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Task>().NewPlayer;

	public void Reset()
	{
		_curStage = NewPlayer.GetUnlockStage();
	}

	private void CountTime()
	{
		long serverTime_tsSec = Misc.GetServerTime_tsSec();
		if (serverTime_tsSec < endTimestampdTime)
		{
			GLMisc.SetActive(label_leftTime, in_enable: true);
			long num = endTimestampdTime - serverTime_tsSec;
			int num2 = (int)(num / 86400);
			int num3 = (int)(num % 86400 / 3600);
			int num4 = (int)(num % 86400 % 3600 / 60);
			if (num2 > 0)
			{
				GLMisc.SetText(label_leftTime, string.Format("{0}{1}{2}{3}", num2, Localization.Get("CS_AutoExportText142"), num3, Localization.Get("CS_AutoExportText144")));
			}
			else
			{
				GLMisc.SetText(label_leftTime, string.Format("{0}{1}{2}{3}", num3, Localization.Get("CS_AutoExportText144"), num4, Localization.Get("CS_AutoExportText146")));
			}
		}
		else
		{
			GLMisc.SetActive(label_leftTime, in_enable: false);
		}
		Invoke("CountTime", 1f);
	}

	private void OnEnable()
	{
		if (endTimestampdTime == 0L)
		{
			CommonActivityData activatedData = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityEntrance>().GetActivatedData(EnumActivitySubType.Guide);
			endTimestampdTime = activatedData.EndTimestamp;
		}
		CountTime();
	}

	private void OnDisable()
	{
		CancelInvoke("CountTime");
	}

	public void Refresh()
	{
		RefreshStageBtns();
		List<TaskData> taskDatas = NewPlayer.GetTaskDatas(_curStage);
		DListTaskList.SetTaskData(taskDatas);
		DListTaskList.InitList();
		int num = 0;
		for (int i = 0; i < taskDatas.Count; i++)
		{
			if (taskDatas.get_Item(i).ShowStatus == 3)
			{
				num++;
			}
		}
		label_pro.text = num + "/" + taskDatas.Count;
		RefreshStageReward();
		GLMisc.SetActive(btn_leftStage, _curStage != 1);
		GLMisc.SetActive(btn_rightStage, _curStage != NewPlayer.stageDataDic.Count);
		float cellWidth = trans_stageGrid.gameObject.SafeAddComponent<UIGrid>().cellWidth;
		float num2 = 0f;
		int num3 = 6;
		if (_curStage >= num3)
		{
			num2 = ((_curStage != NewPlayer.stageDataDic.Count) ? ((float)(-(_curStage - (num3 - 1))) * cellWidth) : ((float)(-(_curStage - num3)) * cellWidth));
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

	private void RefreshStageReward()
	{
		for (int i = 0; i < stageRewards.Length; i++)
		{
			UINode_NewPlayerStageReward uINode_NewPlayerStageReward = stageRewards[i];
			if (uINode_NewPlayerStageReward == null)
			{
				continue;
			}
			int stage = i + 1;
			List<CommonReward> rewards = NewPlayer.GetRewards(stage);
			Ctrl_Task.NewPlayerTaskStageData stageData = NewPlayer.GetStageData(stage);
			List<TaskData> taskDatas = NewPlayer.GetTaskDatas(stage);
			int num = 0;
			for (int j = 0; j < taskDatas.Count; j++)
			{
				if (taskDatas.get_Item(j).ShowStatus == 3)
				{
					num++;
				}
			}
			float porgress = (float)num / (float)taskDatas.Count;
			if (rewards.Count <= 0)
			{
				continue;
			}
			GameData_Item gamedata_item = Singleton<DataHub>.Get().GetData<GameData_Item>(rewards.get_Item(0).itemId);
			if (gamedata_item == null)
			{
				continue;
			}
			bool rewarded = stageData.Rewarded;
			bool canGet = !stageData.Rewarded && stageData.IsAllCompleted();
			bool showName = i == stageRewards.Length - 1 || i == 2;
			uINode_NewPlayerStageReward.RefreshData(gamedata_item, rewards.get_Item(0).count, porgress, canGet, rewarded, showName, () =>
			{
				if (canGet)
				{
					NewPlayer.GetStageReward(stage);
				}
				else
				{
					CommonUI.ShowCommonItemTips(gamedata_item);
				}
			});
		}
	}

	private void RefreshStageBtns()
	{
		int unlockStage = NewPlayer.GetUnlockStage();
		GLMisc.HideAllChild(trans_stageGrid);
		for (int i = 0; i < NewPlayer.stageDataDic.Count; i++)
		{
			int stage = i + 1;
			Transform childWithClone = GLMisc.GetChildWithClone(trans_stageGrid, i.ToString(), trans_stageBtn);
			UIController uIController = childWithClone.gameObject.SafeAddComponent<UIController>();
			if (i < unlockStage)
			{
				uIController.Switch((_curStage == stage) ? 1 : 0);
				GLMisc.AddButtonListener(childWithClone, () =>
				{
					ChangeStage(stage);
				});
			}
			else
			{
				uIController.Switch(2);
				GLMisc.AddButtonListener(childWithClone, TipLocked);
			}
			UI2DSprite childComponent = GLMisc.GetChildComponent<UI2DSprite>(childWithClone, "Content/sprite_textBg");
			GLMisc.SetText(childWithClone, "Content/label_stage", stage.ToString(), childComponent ? childComponent.color : Color.white);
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
			if (NewPlayer.GetUnlockStage() < targetStage)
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
		if (num <= NewPlayer.stageDataDic.Count)
		{
			ChangeStage(num);
		}
	}

	public void CB_ShowCharacter()
	{
		CommonUI.ShowCatalogCharacterView(CharacterId);
	}

	public void CB_GetStageReward()
	{
		NewPlayer.GetStageReward(_curStage);
	}

	public bool HasRewradCanGet()
	{
		if (_curStage != NewPlayer.GetUnlockStage())
		{
			return false;
		}
		return NewPlayer.HasRewradCanGet();
	}
}
