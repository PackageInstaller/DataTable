using System;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;

namespace GameLogic.UI;

public class UI_ActivityCharacter : UIBase
{
	public UILabel uiLabel_deadline;

	public UILabel uiLabel_rest;

	public GameObject uiObj_deadline;

	public UI2DSprite uiSprite_coin;

	public UILabel uiLabel_count;

	[Header("红点")]
	public Transform trans_taskRed;

	public Transform trans_bossRed;

	public Transform trans_dramaRed;

	private Ctrl_ActivityCharacter _ctrl;

	private GameData_Item _coin;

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityCharacter_Main_RefreshDeadline>(CallBack_RefreshDeadline);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityCharacter_Main_RefreshCoin>(CallBack_RefreshCoin);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_ActivityCharacter_TaskRed>(CallBack_RefreshTaskRed);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_ActivityCharacter_BossChallengeRed>(CallBack_RefreshBossChallengeRed);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_ActivityCharacter_DungeonRed>(CallBack_RefreshDungeonRed);
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityCharacter>();
		_deadline = 0L;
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
	}

	public override void BackRefreshUI()
	{
		base.BackRefreshUI();
		RefreshCoin();
		CallBack_RefreshDungeonRed();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityCharacter_Main_RefreshDeadline>(CallBack_RefreshDeadline);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityCharacter_Main_RefreshCoin>(CallBack_RefreshCoin);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_ActivityCharacter_TaskRed>(CallBack_RefreshTaskRed);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_ActivityCharacter_BossChallengeRed>(CallBack_RefreshBossChallengeRed);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_ActivityCharacter_DungeonRed>(CallBack_RefreshDungeonRed);
		_coin = null;
	}

	public override void OpenAnimCompleted()
	{
		base.OpenAnimCompleted();
		SetAnimState("Loop", val: true);
	}

	public void CB_Collection()
	{
		_ctrl.RP_Collection();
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

	public void CB_Boss()
	{
		_ctrl.RP_Boss();
	}

	public void CB_Story()
	{
		_ctrl.RP_Story();
	}

	private void CallBack_RefreshDeadline(long deadline)
	{
		_deadline = deadline;
		if (deadline > 0)
		{
			GLMisc.SetActive(uiObj_deadline, in_enable: true);
			uiLabel_deadline.text = Misc.Timestamp2FormattedString(deadline, "yyyy/MM/dd HH:mm");
		}
		else
		{
			GLMisc.SetActive(uiObj_deadline, in_enable: false);
		}
		RefreshCountDown();
	}

	private void CallBack_RefreshCoin(GameData_Item coin)
	{
		_coin = coin;
		RefreshCoin();
	}

	private void CallBack_RefreshTaskRed()
	{
		bool active = Singleton<RedManager>.Get().CheckActivityCharacterTaskRed();
		GLMisc.SetRedPoint(trans_taskRed, active);
	}

	private void CallBack_RefreshBossChallengeRed()
	{
		bool active = Singleton<RedManager>.Get().CheckActivityCharacterCoinRed();
		GLMisc.SetRedPoint(trans_bossRed, active);
	}

	private void CallBack_RefreshDungeonRed()
	{
		bool active = Singleton<RedManager>.Get().CheckAllActivityDungeonRewardRed(0) || Singleton<RedManager>.Get().CheckAllActivityDungeonRewardRed(1);
		GLMisc.SetRedPoint(trans_dramaRed, active);
	}

	private void RefreshCoin()
	{
		if (_coin != null)
		{
			uiSprite_coin.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(_coin.icon);
			ProtoData_Item itemOfCsvId = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemOfCsvId(_coin.ID);
			if (itemOfCsvId != null)
			{
				uiLabel_count.text = GLMisc.DealItemNum(itemOfCsvId.itemNum);
			}
			else
			{
				uiLabel_count.text = "0";
			}
		}
	}

	private void RefreshCountDown()
	{
		if (_deadline <= 0)
		{
			return;
		}
		long num = _deadline - Misc.GetServerTime_tsSec();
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
}
