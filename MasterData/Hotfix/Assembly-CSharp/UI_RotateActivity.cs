using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UI_RotateActivity : UIBase
{
	public UILabel label_endTime;

	[Header("困难模式")]
	public GameObject uiObj_lock;

	public UILabel label_lockDesc;

	public UILabel label_switch;

	public GameObject uiObj_hardBg;

	public GameObject uiObj_normalBg;

	public GameObject uiObj_noReward;

	public GameObject uiObj_hasReward;

	public Transform trans_rewardAnim;

	public UINode_RotateActivity[] uINode_RotateActivities;

	private Ctrl_RotateActivity ctrl_RotateActivity;

	private GameData_Rotation _currentRotation;

	public override void Init()
	{
		base.Init();
		ctrl_RotateActivity = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_RotateActivity>();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_RotateActivity_RefreshEndTime>(CallBack_RefreshEndTime);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_RotateActivity_RefreshSwitchBtn>(CallBack_RefreshSwitchBtn);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_RotateActivity_RefreshRotateDungeon>(CallBack_RefreshRotateDungeon);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_RotateActivity_RefreshRotateReward>(CallBack_RefreshRotateReward);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_RotateActivity_RefreshTitle>(CallBack_RefreshTitle);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_RotateActivity_RefreshEndTime>(CallBack_RefreshEndTime);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_RotateActivity_RefreshSwitchBtn>(CallBack_RefreshSwitchBtn);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_RotateActivity_RefreshRotateDungeon>(CallBack_RefreshRotateDungeon);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_RotateActivity_RefreshRotateReward>(CallBack_RefreshRotateReward);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_RotateActivity_RefreshTitle>(CallBack_RefreshTitle);
	}

	public override void RequestData()
	{
		base.RequestData();
		ctrl_RotateActivity.RequestData();
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		if (_currentRotation != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke(_currentRotation.Name, PrefabName);
		}
	}

	private void CallBack_RefreshTitle(GameData_Rotation rotateData)
	{
		if (rotateData != null)
		{
			_currentRotation = rotateData;
			Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke(rotateData.Name, PrefabName);
		}
	}

	private void CallBack_RefreshEndTime(DateTime endDate)
	{
		DateTime serverTime_dt = Misc.GetServerTime_dt();
		TimeSpan endTime = endDate - serverTime_dt;
		float num = (float)endTime.TotalSeconds;
		if (num > 0f)
		{
			GLMisc.SetText(label_endTime, GLMisc.ParseTimeStrDHM(endTime));
			DelayInvokeOnce(Math.Max(1f, num), (float pass, float delta) =>
			{
				TimeSpan timeSpan = TimeSpan.FromSeconds(pass);
				TimeSpan timeSpan2 = endTime - timeSpan;
				GLMisc.SetText(label_endTime, GLMisc.ParseTimeStrDHM(timeSpan2));
			}, () =>
			{
				GLMisc.SetText(label_endTime, "---");
			});
		}
		else
		{
			GLMisc.SetText(label_endTime, "---");
		}
	}

	private void CallBack_RefreshSwitchBtn(int mode, GameData_Rotation rotateData)
	{
		if (rotateData == null)
		{
			return;
		}
		GLMisc.SetActive(uiObj_normalBg, mode != 1);
		GLMisc.SetActive(uiObj_hardBg, mode == 1);
		GLMisc.SetText(label_switch, rotateData.Name);
		DateTime serverTime_dt = Misc.GetServerTime_dt();
		DateTime dateTime = Misc.TimeStringDataTime(rotateData.StartDate);
		if (serverTime_dt < dateTime)
		{
			GLMisc.SetActive(uiObj_lock, in_enable: true);
			TimeSpan timeSpan = dateTime - serverTime_dt;
			if (timeSpan.Days > 0)
			{
				string str = GLMisc.StringText("UI_RotateActivityText4", timeSpan.Days.ToString());
				GLMisc.SetText(label_lockDesc, CommonColor.WRed(str));
				return;
			}
			if (timeSpan.Hours > 0)
			{
				string str2 = GLMisc.StringText("UI_RotateActivityText8", timeSpan.Hours.ToString());
				GLMisc.SetText(label_lockDesc, CommonColor.WRed(str2));
				return;
			}
			string str3 = GLMisc.StringText("UI_RotateActivityText9", (timeSpan.Minutes + 1).ToString());
			GLMisc.SetText(label_lockDesc, CommonColor.WRed(str3));
			float val = (float)timeSpan.TotalSeconds;
			DelayInvoke(Math.Max(1f, val), (float pass, float delta) =>
			{
				TimeSpan timeSpan2 = TimeSpan.FromSeconds(pass);
				string str4 = GLMisc.StringText("UI_RotateActivityText9", ((timeSpan - timeSpan2).Minutes + 1).ToString());
				GLMisc.SetText(label_lockDesc, CommonColor.WRed(str4));
			}, () =>
			{
				GLMisc.SetText(label_lockDesc, "---");
				GLMisc.SetActive(uiObj_lock, in_enable: false);
			});
		}
		else
		{
			GLMisc.SetText(label_lockDesc, "---");
			GLMisc.SetActive(uiObj_lock, in_enable: false);
		}
	}

	private void CallBack_RefreshRotateDungeon(int mode, List<CommonRotateActivityData> activityDatas)
	{
		for (int i = 0; i < uINode_RotateActivities.Length; i++)
		{
			uINode_RotateActivities[i].ShowContent(showContent: false);
		}
		for (int j = 0; j < uINode_RotateActivities.Length; j++)
		{
			if (j < activityDatas.Count)
			{
				UINode_RotateActivity item = uINode_RotateActivities[j];
				GLMisc.SetActive(item, in_enable: true);
				CommonRotateActivityData data = activityDatas.get_Item(j);
				item.RefreshState(data.state);
				item.RefreshBg(mode);
				item.RefreshGrade(data.grade);
				item.RefreshPassedInfo(data.scoreInfo);
				item.SetClickAction(() =>
				{
					ctrl_RotateActivity.RP_ClickDungeon(data);
				});
				float delay = 0.05f * (float)j;
				DelayInvoke(delay, () =>
				{
					item.PlayOpenAnim();
					item.ShowContent(showContent: true);
				});
			}
			else
			{
				GLMisc.SetActive(uINode_RotateActivities[j], in_enable: false);
			}
		}
	}

	private void CallBack_RefreshRotateReward(bool hasReward)
	{
		GLMisc.SetActive(uiObj_hasReward, hasReward);
		GLMisc.SetActive(uiObj_noReward, !hasReward);
		if (hasReward)
		{
			GLMisc.PlayAnimation(trans_rewardAnim, "UI_DungeonEntrance_AnchorBR_Sustain");
		}
	}

	public void CB_ClickRewardBtn()
	{
		ctrl_RotateActivity.RP_OpenRewardPanel();
	}

	public void CB_ClickSwitchBtn()
	{
		ctrl_RotateActivity.RP_SwitchMode();
	}

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_dex)
	{
	}

	protected override void callBack_Release_B(int in_dex)
	{
	}
}
