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
using Unity.Mathematics;
using UnityEngine;

public class UI_Passport : UIBase
{
	public DEffect_Toggle dEffect_Toggle;

	public PassportPage_Reward page_Reward;

	public PassportPage_Task page_Task;

	public UITexture texture_banner;

	[Header("等级信息")]
	public UILabel label_time;

	public UILabel label_level;

	public GameObject uiObj_limit;

	public UILabel label_limit;

	public GameObject uiObj_exp;

	public UILabel label_exp;

	public UI2DSprite sprite_exp;

	public GameObject uiObj_buyLvbtn;

	public UILabel label_expMax;

	[Header("奖励界面")]
	public GameObject grid_btns;

	public GameObject uiObj_oneKeyMiddle;

	[Header("红点")]
	public Transform trans_rewardRedpoint;

	public Transform trans_taskRedpoint;

	public Transform trans_taskDayRedPoint;

	public Transform trans_taskWeekRedPoint;

	public Transform trans_taskSeasonRedPoint;

	private Ctrl_Passport ctrl_Passport;

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Passport_RefreshReward>(CallBack_RefreshReward);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Passport_SwitchToggle>(CallBack_SwitchToggle);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Passport_RefreshLevel>(CallBack_RefreshPassportLevel);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Passport_RefreshEndTime>(CallBack_RefreshPassportTime);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Passport_RefreshTask>(CallBack_RefreshTask);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Passport_RefreshBottom>(CallBack_RefreshBottom);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_Passport_RewardRed>(CallBack_RefreshRed);
		ctrl_Passport = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Passport>();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Passport_RefreshReward>(CallBack_RefreshReward);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Passport_SwitchToggle>(CallBack_SwitchToggle);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Passport_RefreshLevel>(CallBack_RefreshPassportLevel);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Passport_RefreshEndTime>(CallBack_RefreshPassportTime);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Passport_RefreshTask>(CallBack_RefreshTask);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Passport_RefreshBottom>(CallBack_RefreshBottom);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_Passport_RewardRed>(CallBack_RefreshRed);
	}

	public override void RequestData()
	{
		base.RequestData();
		ctrl_Passport.RequestData();
		CallBack_RefreshRed();
	}

	public override void BackRefreshUI()
	{
		base.BackRefreshUI();
		ctrl_Passport.FlushData_BackRefreshUI();
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_Passport", PrefabName);
	}

	private void CallBack_RefreshPassportTime(GameData_PassportSeason seasonData)
	{
		ClearDelayFunc();
		if (seasonData != null)
		{
			DateTime dateTime = GLMisc.ParseTimeFormStr(seasonData.SeasonEnd);
			DateTime serverTime_dt = Misc.GetServerTime_dt();
			TimeSpan endTime = dateTime - serverTime_dt;
			GLMisc.SetText(label_time, GLMisc.StringText("UI_PassportText9", GLMisc.ParseTimeStrDH(endTime)));
			float y = (float)endTime.TotalSeconds;
			DelayInvoke(math.max(1f, y), (float pass, float delta) =>
			{
				TimeSpan timeSpan = TimeSpan.FromSeconds(pass);
				TimeSpan timeSpan2 = endTime - timeSpan;
				GLMisc.SetText(label_time, GLMisc.StringText("UI_PassportText9", GLMisc.ParseTimeStrDH(timeSpan2)));
			}, () =>
			{
				GLMisc.SetText(label_time, "");
			});
			RefreshBanner(seasonData.PicBanner);
		}
		else
		{
			GLMisc.SetText(label_time, "");
		}
	}

	private void CallBack_RefreshPassportLevel(int level, int limit, int exp, int weekly_exp_max)
	{
		GLMisc.SetText(label_level, level.ToString());
		if (limit >= weekly_exp_max)
		{
			GLMisc.SetText(label_limit, CommonColor.WRed(limit + "/" + weekly_exp_max));
		}
		else
		{
			GLMisc.SetText(label_limit, limit + "/" + weekly_exp_max);
		}
		if (ctrl_Passport.GetMaxLevel() == level)
		{
			GLMisc.SetActive(uiObj_buyLvbtn, in_enable: false);
			GLMisc.SetActive(label_expMax, in_enable: true);
			GLMisc.SetActive(uiObj_limit, in_enable: false);
			sprite_exp.fillAmount = 1f;
			GLMisc.SetText(label_exp, "");
			uiObj_exp.transform.localPosition = new Vector3(450f, 0f, 0f);
			GameData_PassportLevel passportExpData = DataMisc.GetPassportExpData(level - 1);
			if (passportExpData != null)
			{
				GLMisc.SetText(label_exp, $"{passportExpData.NeedExp}/{passportExpData.NeedExp}");
			}
		}
		else
		{
			GLMisc.SetActive(uiObj_buyLvbtn, in_enable: true);
			GLMisc.SetActive(label_expMax, in_enable: false);
			GLMisc.SetActive(uiObj_limit, in_enable: true);
			uiObj_exp.transform.localPosition = new Vector3(0f, 0f, 0f);
			GameData_PassportLevel passportExpData2 = DataMisc.GetPassportExpData(level);
			if (passportExpData2 != null)
			{
				GLMisc.SetText(label_exp, $"{exp}/{passportExpData2.NeedExp}");
				sprite_exp.fillAmount = (float)exp / (float)passportExpData2.NeedExp;
			}
			else
			{
				GLMisc.SetText(label_exp, "");
				sprite_exp.fillAmount = 1f;
			}
		}
	}

	private void CallBack_SwitchToggle(int page)
	{
		dEffect_Toggle.SwitchTo(page, () =>
		{
			SwitchPage(page);
		}, noSlideAnim: true);
	}

	private void CallBack_RefreshReward(List<GameData_PassportReward> passportRewards, List<int> free_list, List<int> pay_list)
	{
		page_Reward.RefreshList(passportRewards, free_list, pay_list, ctrl_Passport.GetPassportLevel(), ctrl_Passport.IsAdvance());
	}

	private void CallBack_RefreshTask(List<GameData_PassportTask> passportTasks)
	{
		page_Task.RefreshList(passportTasks);
	}

	private void CallBack_RefreshBottom(int advance)
	{
		if (advance < 2)
		{
			GLMisc.SetActive(grid_btns, in_enable: true);
			GLMisc.SetActive(uiObj_oneKeyMiddle, in_enable: false);
		}
		else
		{
			GLMisc.SetActive(grid_btns, in_enable: false);
			GLMisc.SetActive(uiObj_oneKeyMiddle, in_enable: true);
		}
	}

	private void CallBack_RefreshRed()
	{
		GLMisc.SetRedPoint(trans_rewardRedpoint, Singleton<RedManager>.Get().CheckPassportRewardRed(), 145, 55);
		GLMisc.SetRedPoint(trans_taskRedpoint, Singleton<RedManager>.Get().CheckPassportTaskRed(), 145, 55);
		GLMisc.SetRedPoint(trans_taskDayRedPoint, Singleton<RedManager>.Get().CheckPassportTaskRed(1), 180, 55);
		GLMisc.SetRedPoint(trans_taskWeekRedPoint, Singleton<RedManager>.Get().CheckPassportTaskRed(2), 180, 55);
		GLMisc.SetRedPoint(trans_taskSeasonRedPoint, Singleton<RedManager>.Get().CheckPassportTaskRed(3), 180, 55);
	}

	private void RefreshBanner(string banner)
	{
		GLMisc.SetUITexture(texture_banner, GLMisc.LoadUITexture(banner, "Passport"));
	}

	private void SwitchPage(int page)
	{
		if (page == 0)
		{
			page_Reward.Show();
			page_Task.Hide();
		}
		else
		{
			page_Task.Show();
			page_Reward.Hide();
		}
	}

	public void CB_ClickRewardBtn()
	{
		dEffect_Toggle.SwitchTo(0, () =>
		{
			SwitchPage(0);
			ctrl_Passport.SwitchPage(0);
		});
	}

	public void CB_ClickTaskBtn()
	{
		dEffect_Toggle.SwitchTo(1, () =>
		{
			SwitchPage(1);
			ctrl_Passport.SwitchPage(1);
		});
	}

	public void CB_ClickDailyBtn()
	{
		page_Task.SwitchPage(0, () =>
		{
			ctrl_Passport.SwitchTaskPage(0);
		});
	}

	public void CB_ClickWeekBtn()
	{
		page_Task.SwitchPage(1, () =>
		{
			ctrl_Passport.SwitchTaskPage(1);
		});
	}

	public void CB_ClickSeasonBtn()
	{
		page_Task.SwitchPage(2, () =>
		{
			ctrl_Passport.SwitchTaskPage(2);
		});
	}

	public void CB_ClickOneKeyTask()
	{
		ctrl_Passport.RP_OneKeyTask();
	}

	public void CB_ClickOneKeyGetReward()
	{
		ctrl_Passport.RP_OneKeyGetReward();
	}

	public void CB_ClickBuyLvBtn()
	{
		if (!ctrl_Passport.CheckIsTimeEnd())
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_PassportBuyLv });
		}
	}

	public void CB_ClickAdvanceBtn()
	{
		if (!ctrl_Passport.CheckIsTimeEnd())
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_PassportAdvance });
		}
	}

	public void CB_ClickCoreViewBtn()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_PassportCoreView });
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
