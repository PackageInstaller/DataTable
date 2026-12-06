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

public class UI_ActivityExploreSup : UIBase
{
	private readonly int WEAK_WIDTH_START = 224;

	private readonly int WEAK_WIDTH_INTERVAL = 82;

	[Header("截止时间")]
	public UILabel uiLabel_rest;

	[Header("活动代币")]
	public GameObject uiObj_coin;

	public UILabel uiLabel_coin;

	public UI2DSprite uiSprite_coin;

	[Header("关卡信息")]
	public UILabel uiLabel_dungeonNum;

	public UILabel uiLabel_dungeonName;

	[Header("探索进度")]
	public UILabel uiLabel_progPercent;

	public UILabel uiLabel_prog;

	public UI2DSprite uiSprite_prog;

	[Header("收集道具")]
	public Component_Coin component_Coin;

	[Header("探索队伍")]
	public UICtrl_Teammate[] arrCtrl_teammate = new UICtrl_Teammate[TeamSystem.TEAM_COUNT_MAX];

	[Header("怪物弱点")]
	public UI2DSprite uiSprite_weakBg;

	public GameObject uiObj_noWeak;

	public TeamElementAnim[] arrScript_weakAnim = new TeamElementAnim[3];

	public GameObject uiObj_weakFull;

	public GameObject uiObj_weakNone;

	[Header("红点")]
	public Transform trans_taskRed;

	private Ctrl_ActivityExploreSup _ctrl;

	private long _deadline;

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityCharacterSup_Explore_RefreshDeadline>(CallBack_RefreshDeadline);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityCharacterSup_Explore_RefreshDungeonInfo>(CallBack_RefreshDungeonInfo);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityCharacterSup_Explore_RefreshProg>(CallBack_RefreshExploreProg);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityCharacterSup_Explore_RefreshItem>(CallBack_RefreshExploreItem);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityCharacterSup_Explore_RefreshTeam>(CallBack_RefreshTeam);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_ActivityCharacterSup_DailyTaskRed>(CallBack_RefreshTaskRed);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_ActivityCharacterSup_AchievementRed>(CallBack_RefreshTaskRed);
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityExploreSup>();
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_DaiBi_Explore", PrefabName);
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl.RP_RequestData();
		CallBack_RefreshTaskRed();
	}

	protected override void UIUpdate()
	{
		base.UIUpdate();
		RefreshCountDown();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityCharacterSup_Explore_RefreshDeadline>(CallBack_RefreshDeadline);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityCharacterSup_Explore_RefreshDungeonInfo>(CallBack_RefreshDungeonInfo);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityCharacterSup_Explore_RefreshProg>(CallBack_RefreshExploreProg);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityCharacterSup_Explore_RefreshItem>(CallBack_RefreshExploreItem);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityCharacterSup_Explore_RefreshTeam>(CallBack_RefreshTeam);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_ActivityCharacterSup_DailyTaskRed>(CallBack_RefreshTaskRed);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_ActivityCharacterSup_AchievementRed>(CallBack_RefreshTaskRed);
	}

	public void CB_Coin()
	{
		_ctrl.RP_Coin();
	}

	public void CB_GotoGacha()
	{
		_ctrl.RP_GotoGacha();
	}

	public void CB_GotoTeam()
	{
		_ctrl.RP_GotoTeam();
	}

	public void CB_Explore()
	{
		_ctrl.RP_Explore();
	}

	public void CB_CheckWeak()
	{
		_ctrl.RP_CheckWeak();
	}

	public void CB_CheckEnemy()
	{
		_ctrl.RP_CheckEnemy();
	}

	public void CB_Shop()
	{
		_ctrl.RP_Shop();
	}

	public void CB_Task()
	{
		_ctrl.RP_Task();
	}

	private void CallBack_RefreshDeadline(long deadline)
	{
		_deadline = deadline;
		RefreshCountDown();
	}

	private void CallBack_RefreshDungeonInfo(GameData_Dungeon data)
	{
		if (data != null)
		{
			string[] array = data.name.Split('|');
			if (array.Length >= 2)
			{
				uiLabel_dungeonNum.text = array[0];
				uiLabel_dungeonName.text = ":" + array[1];
			}
			else if (array.Length == 1)
			{
				uiLabel_dungeonNum.text = string.Empty;
				uiLabel_dungeonName.text = array[0];
			}
			else
			{
				uiLabel_dungeonNum.text = string.Empty;
				uiLabel_dungeonName.text = string.Empty;
			}
		}
	}

	private void CallBack_RefreshExploreProg(int current, int total)
	{
		uiLabel_prog.text = $"{current}/{total}";
		float num = ((total > 0) ? ((float)current / (float)total) : 0f);
		uiLabel_progPercent.text = (num * 100f).ToString("f0");
		uiSprite_prog.fillAmount = num;
	}

	private void CallBack_RefreshExploreItem(GameData_Item item, int count)
	{
		if (item != null)
		{
			component_Coin.SetItemId(item.ID);
		}
		else
		{
			component_Coin.SetItemId(0);
		}
	}

	private void CallBack_RefreshTeam(CompTeammateData[] arrCompData, List<int> listWeak)
	{
		for (int i = 0; i < arrCtrl_teammate.Length; i++)
		{
			if (i < arrCompData.Length)
			{
				arrCtrl_teammate[i].RefreshBuddy(arrCompData[i]);
			}
			else
			{
				arrCtrl_teammate[i].RefreshBuddy(CompTeammateData.Default);
			}
		}
		List<int> list = new List<int>();
		for (int j = 0; j < arrCompData.Length; j++)
		{
			int num = j;
			if (num < arrCompData.Length && arrCompData[num].buddy != null && int.TryParse(arrCompData[num].buddy.ElementType, out var result))
			{
				list.Add(result);
			}
		}
		int num2 = 0;
		int num3 = 0;
		if (listWeak != null && listWeak.Count > 0)
		{
			num2 = listWeak.Count;
			uiSprite_weakBg.width = WEAK_WIDTH_START + listWeak.Count * WEAK_WIDTH_INTERVAL;
			GLMisc.SetActive(uiObj_noWeak, in_enable: false);
			for (int k = 0; k < arrScript_weakAnim.Length; k++)
			{
				if (k < listWeak.Count)
				{
					GLMisc.SetActive(arrScript_weakAnim[k].gameObject, in_enable: true);
					bool flag = list.Contains(listWeak.get_Item(k));
					if (flag)
					{
						num3++;
						list.Remove(listWeak.get_Item(k));
					}
					arrScript_weakAnim[k].Refresh(listWeak.get_Item(k), flag);
				}
				else
				{
					GLMisc.SetActive(arrScript_weakAnim[k].gameObject, in_enable: false);
				}
			}
		}
		else
		{
			uiSprite_weakBg.width = WEAK_WIDTH_START + WEAK_WIDTH_INTERVAL;
			GLMisc.SetActive(uiObj_noWeak, in_enable: true);
			for (int l = 0; l < arrScript_weakAnim.Length; l++)
			{
				GLMisc.SetActive(arrScript_weakAnim[l].gameObject, in_enable: false);
			}
		}
		if (num2 == 0 || num3 == 0)
		{
			GLMisc.SetActive(uiObj_weakFull, in_enable: false);
			GLMisc.SetActive(uiObj_weakNone, in_enable: true);
			for (int m = 0; m < arrScript_weakAnim.Length; m++)
			{
				if (m < listWeak.Count)
				{
					arrScript_weakAnim[m].Active(allActive: false);
				}
			}
			return;
		}
		if (num3 == num2)
		{
			GLMisc.SetActive(uiObj_weakFull, in_enable: true);
			GLMisc.SetActive(uiObj_weakNone, in_enable: false);
			for (int n = 0; n < arrScript_weakAnim.Length; n++)
			{
				if (n < listWeak.Count)
				{
					arrScript_weakAnim[n].Active(allActive: true);
				}
			}
			return;
		}
		GLMisc.SetActive(uiObj_weakFull, in_enable: false);
		GLMisc.SetActive(uiObj_weakNone, in_enable: true);
		for (int num4 = 0; num4 < arrScript_weakAnim.Length; num4++)
		{
			if (num4 < listWeak.Count)
			{
				arrScript_weakAnim[num4].Active(allActive: false);
			}
		}
	}

	private void CallBack_RefreshTaskRed()
	{
		bool active = Singleton<RedManager>.Get().CheckActivityCharacterDailyTaskRed() || Singleton<RedManager>.Get().CheckActivityCharacterAchievementAllRed();
		GLMisc.SetRedPoint(trans_taskRed, active);
	}

	private void RefreshCountDown()
	{
		double num = _deadline - Misc.GetServerTime_tsSec();
		if (num > 0.0)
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
}
