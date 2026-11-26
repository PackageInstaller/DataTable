using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.KiboArenaSystem;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.KiboDuelSimulator;
using Protocal.ProtoID;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("PageFailureKiboDuel")]
public class PageFailureKiboDuel : PageFailureSettlement
{
	private bool ReStratTimeLimit;

	private int ReStratTimeLimitTime;

	private float lastTime;

	protected override int m_configId => 30001;

	protected override bool m_showStatBtn => true;

	protected override bool m_showExitBtn => true;

	protected override bool m_showRestartBtn => true;

	protected override bool m_showReportBtn => ReportStore.GetStore().IsKiboDuelReportEnabled();

	protected override Vector2 m_btnOffset => new Vector2(6.67f, 0f);

	protected override void InitPage()
	{
		base.InitPage();
		AudioManager.Play("Play_SFX_System_Dungeon_Info_Loose");
		if (!AzurWorld.KiboArenaSystemMgr.isInArena)
		{
			AudioManager.Play("Set_State_State_Battle_BattleLevel_Lose");
		}
		ReStratTimeLimitTime = TDGameTable.GetDataByDefaultInt("KIBO_DUEL_PVP_INVITE_CD", 3);
		m_TimerComponent.AddTimer("ReStartTimeLimit", (float f) =>
		{
			if (ReStratTimeLimit)
			{
				lastTime -= f;
				if (lastTime <= 0f)
				{
					ReStratTimeLimit = false;
				}
			}
		});
		if (AzurWorld.KiboArenaSystemMgr.GetCurKiboArenaMode() == EKiboArenaMode.pvpInvite)
		{
			SetBtnsShow(isReturnShow: true, isRestartShow: true, isBack2MatchShow: false);
		}
		else if (AzurWorld.KiboArenaSystemMgr.GetCurKiboArenaMode() == EKiboArenaMode.pvpMatch)
		{
			SetBtnsShow(isReturnShow: true, isRestartShow: false, isBack2MatchShow: true);
		}
		else if (AzurWorld.KiboArenaSystemMgr.GetCurKiboArenaMode() == EKiboArenaMode.pve)
		{
			_ = TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(StoreManager.GetStore<KiBoDuelStore>().GetCurChallengeLevelId()).isRechallenge;
			SetBtnsShow(isReturnShow: true, isRestartShow: true, isBack2MatchShow: false);
		}
		if (AzurWorld.KiboArenaSystemMgr.GetIsRankMode() && options is PageFailureKiboDuelOptions { Result: not EKiboArenaResult.Draw })
		{
			SetBtnsRootShow(isShow: false);
			SetBlockClickActive(isActive: true);
			m_TimerComponent.AddTimerOnce("openRankPageWait", (float timerOut) =>
			{
				UIManager.Open("pageKiboDuelPVPRankChange");
				UIManager.UnregisterEvent(EUIStatus.Closed, OnPageClosed);
				UIManager.RegisterEvent(EUIStatus.Closed, OnPageClosed);
			}, 3f);
		}
		ExternalManager.DispatchEvent(EExternalEventType.PetFightEnd);
	}

	protected override bool CanOpenJumpBtn()
	{
		return !AzurWorld.KiboDuelSystemMgr.IsCurrentTrialDuel();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		bool flag = options is PageFailureKiboDuelOptions pageFailureKiboDuelOptions && pageFailureKiboDuelOptions.Result == EKiboArenaResult.Draw;
		m_activeDefeat.Value = !flag;
		m_activeDraw.Value = flag;
		UIManager.RegisterEvent(EUIStatus.PreOpen, OnPagePreOpen);
	}

	public override void OnClose()
	{
		base.OnClose();
		m_TimerComponent.RemoveTimer("ReStartTimeLimit");
		if (AzurWorld.KiboArenaSystemMgr.GetIsRankMode())
		{
			m_TimerComponent.RemoveTimer("openRankPageWait");
			UIManager.UnregisterEvent(EUIStatus.Closed, OnPageClosed);
		}
		LuaTable table = LuaShitManager.GetTable("L_PetDuelStore");
		table.DoAction("resetPetExpInfo");
		table.DoAction("resetAreaLevelRecordData");
		UIManager.UnregisterEvent(EUIStatus.PreOpen, OnPagePreOpen);
	}

	protected override void OnClickStat()
	{
		UIManager.Open("pagePetDuelStatistics");
	}

	private void OnPagePreOpen(EUIStatus eState, VarList args)
	{
		if (args.GetString(0) == "pageGuideSkip")
		{
			LuaShitManager.GuideManager.DoAction("stopAllGuide", t1: true);
		}
	}

	protected override void OnClickExit()
	{
		SetCloseUI();
		if (Macro.IsKiboDuelSimulator)
		{
			KiboDuelSimulatorManager.instance.ExitBattle();
			AzurWorld.KiboDuelSystemMgr.QuitKiBoDuel();
		}
		else
		{
			NetManager.SendMessage(CSProtoIDType.CSProtoMultiCampaignQuit);
		}
	}

	protected override void OnClickRestart()
	{
		SetCloseUI();
		if (Macro.IsKiboDuelSimulator)
		{
			KiboDuelSimulatorManager.instance.ExitBattle();
			AzurWorld.KiboDuelSystemMgr.QuitKiBoDuel();
		}
		else if (AzurWorld.KiboArenaSystemMgr.isInArena)
		{
			if (!AzurWorld.KiboDuelSystemMgr.CheckValidArenaFormationAndTip())
			{
				return;
			}
			if (ReStratTimeLimit)
			{
				AzurWorld.FlymsgManager.ShowNormalMsg(string.Format(TDWordsTable.GetValue("ui_kiboDuel_92"), Mathf.CeilToInt(lastTime)));
				return;
			}
			lastTime = ReStratTimeLimitTime;
			ReStratTimeLimit = true;
			AzurWorld.UIRestoreMgr.AddTagCount();
			AzurWorld.KiboDuelSystemMgr.SendArenaRestart(() =>
			{
				if (AzurWorld.KiboArenaSystemMgr.isPVE)
				{
					UIManager.Close(name);
				}
			});
		}
		else
		{
			AzurWorld.UIRestoreMgr.AddTagCount();
			AzurWorld.KiboDuelSystemMgr.RestartKiBoDuel();
			UIManager.Close(name);
		}
	}

	protected override void OnClickBack2Match()
	{
		if (AzurWorld.KiboArenaSystemMgr.GetIsRankMode())
		{
			if (!AzurWorld.KiboArenaSystemMgr.CheckIsInSeason() || AzurWorld.KiboArenaSystemMgr.CheckIsNewSeacon())
			{
				WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("ui_kiboDuel_74"));
			}
			else if (AzurWorld.KiboArenaSystemMgr.CheckAndTipIsInMatchTime())
			{
				LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
				luaOptions.table.Set("mode", 5);
				luaOptions.table.Set("isRank", AzurWorld.KiboArenaSystemMgr.GetIsRankMode());
				luaOptions.table.Set("dontBack2RootWhenClose", value: true);
				UIManager.Open("pagePetDuelMain", luaOptions);
			}
		}
		else
		{
			LuaUIOptions luaOptions2 = UIManager.luaMiddleware.GetLuaOptions();
			luaOptions2.table.Set("mode", 5);
			luaOptions2.table.Set("isRank", AzurWorld.KiboArenaSystemMgr.GetIsRankMode());
			luaOptions2.table.Set("dontBack2RootWhenClose", value: true);
			UIManager.Open("pagePetDuelMain", luaOptions2);
		}
	}

	protected override void OnClickReportPlayer()
	{
		ReportStore.GetStore().TryOpenKiboDuelReportBox();
	}

	public override void SetOptions(UIOptions options)
	{
		base.options = ((options != null) ? options : new PageFailureKiboDuelOptions(EKiboArenaResult.Lose));
	}

	private void OnPageClosed(EUIStatus id, VarList args)
	{
		if (string.Equals(args.GetString(0), "pageKiboDuelPVPRankChange"))
		{
			SetBtnsRootShow(isShow: true);
			SetBlockClickActive(isActive: false);
		}
	}
}
