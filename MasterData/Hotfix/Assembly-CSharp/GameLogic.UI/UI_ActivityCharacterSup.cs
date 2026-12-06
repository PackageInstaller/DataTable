using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UI_ActivityCharacterSup : UIBase
{
	public UILabel uiLabel_rest;

	[Header("BossFight")]
	public GameObject uiObj_closeBossFight;

	public GameObject uiObj_unreachBossFight;

	public UILabel uiLabel_restBossFight;

	[Header("StoryHard")]
	public GameObject uiObj_closeStoryHard;

	public GameObject uiObj_unreachStoryHard;

	public UILabel uiLabel_restStoryHard;

	[Header("Explore")]
	public GameObject uiObj_closeExplore;

	public GameObject uiObj_unreachExplore;

	public UILabel uiLabel_restExplore;

	[Header("红点")]
	public Transform trans_taskRed;

	public Transform trans_bossRed;

	public Transform trans_normalRed;

	public Transform trans_hardRed;

	private Ctrl_ActivityCharacterSup _ctrl;

	private GameData_Item _coin;

	private long _deadlineTotal;

	private long _startBossFight;

	private long _startStoryHard;

	private long _startExplore;

	private long _endBossFight;

	private long _endStoryHard;

	private long _endExplore;

	private List<GameData_Dungeon> _preDungeons;

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	protected override void setupDelegateCmd()
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityCharacterSup_Main_RefreshDeadline>(CallBack_RefreshDeadline);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityCharacterSup_Main_RefreshBossFightTime>(CallBack_RefreshBossFightTime);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityCharacterSup_Main_RefreshStoryHardTime>(CallBack_RefreshStoryHardTime);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityCharacterSup_Main_RefreshExploreTime>(CallBack_RefreshExploreTime);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_ActivityCharacterSup_DailyTaskRed>(CallBack_RefreshTaskRed);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_ActivityCharacterSup_AchievementRed>(CallBack_RefreshTaskRed);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_ActivityCharacterSup_BossChallengeRed>(CallBack_RefreshBossChallengeRed);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_ActivityCharacterSup_DungeonNormalRed>(CallBack_RefreshDungeonNormalRed);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_ActivityCharacterSup_DungeonHardRed>(CallBack_RefreshDungeonHardRed);
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityCharacterSup>();
		_deadlineTotal = 0L;
		_startBossFight = 0L;
		_startStoryHard = 0L;
		_startExplore = 0L;
		_endBossFight = 0L;
		_endStoryHard = 0L;
		_endExplore = 0L;
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl.RP_RequestData();
		CallBack_RefreshTaskRed();
		CallBack_RefreshBossChallengeRed();
	}

	protected override void UIUpdate()
	{
		base.UIUpdate();
		RefreshCountDown();
		RefreshBossFightTime();
		RefreshStoryHardTime();
		RefreshExploreTime();
	}

	public override void BackRefreshUI()
	{
		base.BackRefreshUI();
		CallBack_RefreshDungeonNormalRed();
		CallBack_RefreshDungeonHardRed();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityCharacterSup_Main_RefreshDeadline>(CallBack_RefreshDeadline);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityCharacterSup_Main_RefreshBossFightTime>(CallBack_RefreshBossFightTime);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityCharacterSup_Main_RefreshStoryHardTime>(CallBack_RefreshStoryHardTime);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityCharacterSup_Main_RefreshExploreTime>(CallBack_RefreshExploreTime);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_ActivityCharacterSup_DailyTaskRed>(CallBack_RefreshTaskRed);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_ActivityCharacterSup_AchievementRed>(CallBack_RefreshTaskRed);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_ActivityCharacterSup_BossChallengeRed>(CallBack_RefreshBossChallengeRed);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_ActivityCharacterSup_DungeonNormalRed>(CallBack_RefreshDungeonNormalRed);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_ActivityCharacterSup_DungeonHardRed>(CallBack_RefreshDungeonHardRed);
		_coin = null;
	}

	public void CB_BossFight()
	{
		_ctrl.RP_BossFight();
	}

	public void CB_Shop()
	{
		_ctrl.RP_Shop();
	}

	public void CB_Coin()
	{
		_ctrl.RP_Coin();
	}

	public void CB_Task()
	{
		_ctrl.RP_Task();
	}

	public void CB_Record()
	{
		_ctrl.RP_Record();
	}

	public void CB_StoryNormal()
	{
		_ctrl.RP_StoryNormal();
	}

	public void CB_StoryHard()
	{
		_ctrl.RP_StoryHard();
	}

	public void CB_Explore()
	{
		_ctrl.RP_Explore();
	}

	private void CallBack_RefreshDeadline(long deadlineTotal)
	{
		_deadlineTotal = deadlineTotal;
		RefreshCountDown();
	}

	private void CallBack_RefreshBossFightTime(long start, long end)
	{
		_startBossFight = start;
		_endBossFight = end;
		RefreshBossFightTime();
	}

	private void CallBack_RefreshStoryHardTime(long start, long end, List<GameData_Dungeon> preDungeons)
	{
		_startStoryHard = start;
		_endStoryHard = end;
		_preDungeons = preDungeons;
		RefreshStoryHardTime();
	}

	private void CallBack_RefreshExploreTime(long start, long end)
	{
		_startExplore = start;
		_endExplore = end;
		RefreshExploreTime();
	}

	private void CallBack_RefreshTaskRed()
	{
		bool active = Singleton<RedManager>.Get().CheckActivityCharacterDailyTaskRed() || Singleton<RedManager>.Get().CheckActivityCharacterAchievementAllRed();
		GLMisc.SetRedPoint(trans_taskRed, active);
	}

	private void CallBack_RefreshBossChallengeRed()
	{
		bool active = Singleton<RedManager>.Get().CheckActivityCharacterSupCoinRed();
		GLMisc.SetRedPoint(trans_bossRed, active);
	}

	private void CallBack_RefreshDungeonNormalRed()
	{
		bool active = Singleton<RedManager>.Get().CheckAllActivityDungeonSupRewardRed(0);
		GLMisc.SetRedPoint(trans_normalRed, active);
	}

	private void CallBack_RefreshDungeonHardRed()
	{
		bool active = Singleton<RedManager>.Get().CheckAllActivityDungeonSupRewardRed(1);
		GLMisc.SetRedPoint(trans_hardRed, active);
	}

	private void RefreshCountDown()
	{
		if (_deadlineTotal <= 0)
		{
			return;
		}
		long num = _deadlineTotal - Misc.GetServerTime_tsSec();
		if (num > 0)
		{
			TimeSpan timeSpan = TimeSpan.FromSeconds(num);
			if (timeSpan.TotalHours > 24.0)
			{
				uiLabel_rest.text = string.Format(Localization.Get("UI_MaiQi_CountDown"), timeSpan.Days, timeSpan.Hours);
			}
			else
			{
				uiLabel_rest.text = string.Format(Localization.Get("UI_MaiQi_CountDown2"), timeSpan.Hours, timeSpan.Minutes);
			}
		}
		else
		{
			uiLabel_rest.text = "--";
		}
	}

	private void RefreshBossFightTime()
	{
		if (_endBossFight > 0)
		{
			if (_endBossFight - Misc.GetServerTime_tsSec() > 0)
			{
				GLMisc.SetActive(uiObj_closeBossFight, in_enable: false);
			}
			else
			{
				GLMisc.SetActive(uiObj_closeBossFight, in_enable: true);
			}
		}
		else
		{
			GLMisc.SetActive(uiObj_closeBossFight, in_enable: false);
		}
		if (_startBossFight > 0 && _endBossFight > 0 && _endBossFight - Misc.GetServerTime_tsSec() > 0)
		{
			long num = _startBossFight - Misc.GetServerTime_tsSec();
			if (num > 0)
			{
				TimeSpan timeSpan = TimeSpan.FromSeconds(num);
				if (timeSpan.TotalDays > 1.0)
				{
					uiLabel_restBossFight.text = string.Format(Localization.Get("UI_DaiBi_ActivityOpenD"), Mathf.CeilToInt((float)timeSpan.TotalDays));
				}
				else if (timeSpan.TotalHours > 1.0)
				{
					uiLabel_restBossFight.text = string.Format(Localization.Get("UI_DaiBi_ActivityOpenH"), Mathf.CeilToInt((float)timeSpan.TotalHours));
				}
				else
				{
					uiLabel_restBossFight.text = string.Format(Localization.Get("UI_DaiBi_ActivityOpenM"), Mathf.CeilToInt((float)timeSpan.TotalMinutes));
				}
				GLMisc.SetActive(uiObj_unreachBossFight, in_enable: true);
			}
			else
			{
				GLMisc.SetActive(uiObj_unreachBossFight, in_enable: false);
			}
		}
		else
		{
			GLMisc.SetActive(uiObj_unreachBossFight, in_enable: false);
		}
	}

	private void RefreshStoryHardTime()
	{
		if (_endStoryHard > 0)
		{
			if (_endStoryHard - Misc.GetServerTime_tsSec() > 0)
			{
				GLMisc.SetActive(uiObj_closeStoryHard, in_enable: false);
			}
			else
			{
				GLMisc.SetActive(uiObj_closeStoryHard, in_enable: true);
			}
		}
		else
		{
			GLMisc.SetActive(uiObj_closeStoryHard, in_enable: false);
		}
		if (_startStoryHard > 0 && _endStoryHard > 0 && _endStoryHard - Misc.GetServerTime_tsSec() > 0)
		{
			long num = _startStoryHard - Misc.GetServerTime_tsSec();
			if (num > 0)
			{
				TimeSpan timeSpan = TimeSpan.FromSeconds(num);
				if (timeSpan.TotalDays > 1.0)
				{
					uiLabel_restStoryHard.text = string.Format(Localization.Get("UI_DaiBi_ActivityOpenD"), Mathf.CeilToInt((float)timeSpan.TotalDays));
				}
				else if (timeSpan.TotalHours > 1.0)
				{
					uiLabel_restStoryHard.text = string.Format(Localization.Get("UI_DaiBi_ActivityOpenH"), Mathf.CeilToInt((float)timeSpan.TotalHours));
				}
				else
				{
					uiLabel_restStoryHard.text = string.Format(Localization.Get("UI_DaiBi_ActivityOpenM"), Mathf.CeilToInt((float)timeSpan.TotalMinutes));
				}
				GLMisc.SetActive(uiObj_unreachStoryHard, in_enable: true);
				return;
			}
			if (_preDungeons == null)
			{
				GLMisc.SetActive(uiObj_closeStoryHard, in_enable: true);
				GLMisc.SetActive(uiObj_unreachStoryHard, in_enable: false);
				return;
			}
			bool flag = true;
			GameData_Dungeon gameData_Dungeon = null;
			for (int i = 0; i < _preDungeons.Count; i++)
			{
				if (!Singleton<DungeonDataManager>.Get().IsDungeonPassed(_preDungeons.get_Item(i).ID))
				{
					flag = false;
					gameData_Dungeon = _preDungeons.get_Item(i);
					break;
				}
			}
			if (!flag && gameData_Dungeon != null)
			{
				GLMisc.SetActive(uiObj_closeStoryHard, in_enable: false);
				GLMisc.SetActive(uiObj_unreachStoryHard, in_enable: true);
				uiLabel_restStoryHard.text = string.Format(Localization.Get("Common_DungeonLock_Tip3"), gameData_Dungeon.name);
			}
			else
			{
				GLMisc.SetActive(uiObj_closeStoryHard, in_enable: false);
				GLMisc.SetActive(uiObj_unreachStoryHard, in_enable: false);
			}
		}
		else
		{
			GLMisc.SetActive(uiObj_unreachStoryHard, in_enable: false);
		}
	}

	private void RefreshExploreTime()
	{
		if (_endExplore > 0)
		{
			if (_endExplore - Misc.GetServerTime_tsSec() > 0)
			{
				GLMisc.SetActive(uiObj_closeExplore, in_enable: false);
			}
			else
			{
				GLMisc.SetActive(uiObj_closeExplore, in_enable: true);
			}
		}
		else
		{
			GLMisc.SetActive(uiObj_closeExplore, in_enable: false);
		}
		if (_startExplore > 0 && _endExplore > 0 && _endExplore - Misc.GetServerTime_tsSec() > 0)
		{
			long num = _startExplore - Misc.GetServerTime_tsSec();
			if (num > 0)
			{
				TimeSpan timeSpan = TimeSpan.FromSeconds(num);
				if (timeSpan.TotalDays > 1.0)
				{
					uiLabel_restExplore.text = string.Format(Localization.Get("UI_DaiBi_ActivityOpenD"), Mathf.CeilToInt((float)timeSpan.TotalDays));
				}
				else if (timeSpan.TotalHours > 1.0)
				{
					uiLabel_restExplore.text = string.Format(Localization.Get("UI_DaiBi_ActivityOpenH"), Mathf.CeilToInt((float)timeSpan.TotalHours));
				}
				else
				{
					uiLabel_restExplore.text = string.Format(Localization.Get("UI_DaiBi_ActivityOpenM"), Mathf.CeilToInt((float)timeSpan.TotalMinutes));
				}
				GLMisc.SetActive(uiObj_unreachExplore, in_enable: true);
			}
			else
			{
				GLMisc.SetActive(uiObj_unreachExplore, in_enable: false);
			}
		}
		else
		{
			GLMisc.SetActive(uiObj_unreachExplore, in_enable: false);
		}
	}
}
