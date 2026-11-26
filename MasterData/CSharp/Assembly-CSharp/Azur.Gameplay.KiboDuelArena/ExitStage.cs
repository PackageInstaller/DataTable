using System;
using AK.Wwise;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Settlement;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Azur.Gameplay.KiboDuelArena;

public class ExitStage : BaseStage
{
	private const float SETTLE_ANIM_DURATION = 2.1f;

	private bool m_ExitComplete;

	public override EKiboDuelStageType StageType => EKiboDuelStageType.Exit;

	public override void OnEnter()
	{
		base.OnEnter();
		m_ExitComplete = false;
		NetManager.AddListener<CSKiboDuelArenaRestartConfirm>(CSProtoIDType.CSProtoArenaRestartConfirm, OnCSProtoArenaRestartConfirm);
		NetManager.AddListener<CSKiboDuelArenaRestartConfirm>(CSProtoIDType.SCProtoArenaRestartConfirm, OnSCProtoArenaRestartConfirm);
		AzurWorld.KiboDuelArenaMgr.ClearAreaEffect();
		PerformExit().Forget();
	}

	public override void OnExit()
	{
		base.OnExit();
		NetManager.RemoveListener<CSKiboDuelArenaRestartConfirm>(CSProtoIDType.CSProtoArenaRestartConfirm, OnCSProtoArenaRestartConfirm);
		NetManager.RemoveListener<CSKiboDuelArenaRestartConfirm>(CSProtoIDType.SCProtoArenaRestartConfirm, OnSCProtoArenaRestartConfirm);
		CheckclearPage();
		AzurWorld.KiboDuelArenaMgr.SetEnemyLeave(isEnemyLeave: false);
	}

	private async UniTaskVoid PerformExit()
	{
		EKiboArenaResult result = CheckIsWin();
		AzurWorld.KiboDuelArenaMgr.DestroyGuideEntity();
		UIManager.Open("PageCommonSettlement", new CommonUIOptions<EKiboArenaResult>
		{
			value1 = result
		});
		await UniTask.Delay(TimeSpan.FromSeconds(2.0999999046325684));
		int curChallengeLevelId = StoreManager.GetStore<KiBoDuelStore>().GetCurChallengeLevelId();
		int intVal = TDGameTable.GetData("KIBO_DUEL_ARENA_MODE_TARGET_SCORE").intVal;
		int score = StoreManager.GetStore<KiboArenaStore>().GetScore(isSelf: true);
		int score2 = StoreManager.GetStore<KiboArenaStore>().GetScore(isSelf: false);
		bool isFirst = AzurWorld.KiboDuelArenaMgr.KiboDuelArenaResultInfo.isFirst;
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		luaOptions.Set("winStatus", result == EKiboArenaResult.Win);
		luaOptions.Set("duelTime", AzurWorld.KiboDuelArenaMgr.KiboDuelArenaResultInfo.clearanceTime);
		luaOptions.Set("duelId", (curChallengeLevelId != 0) ? curChallengeLevelId : 1001);
		luaOptions.Set("isFirstWin", isFirst);
		luaOptions.Set("blueHp", score2);
		luaOptions.Set("blueHpPercent", score2 / intVal);
		luaOptions.Set("redHpPercent", score / intVal);
		AzurWorld.KiboDuelArenaMgr.RemoveTimeScaleChange();
		if (UIManager.IsPageShowed("pageKiboDuelPVPLoading"))
		{
			UIManager.Close("pageKiboDuelPVPLoading");
		}
		if (UIManager.IsPageShowed("PageCommonSettlement"))
		{
			UIManager.Close("PageCommonSettlement");
		}
		if (result == EKiboArenaResult.Win)
		{
			UIManager.Open("pagePetFinishDuel", luaOptions);
			AudioManager.Play("Set_State_GamePlay_Qibo_Ring_PVP_Battle_Win");
		}
		else
		{
			ClassManager.Free(luaOptions);
			AzurWorld.SettlementMgr.OpenFailSettle(ESettleType.KiboDuelFail, ESettleCondition.SkillEnd, new PageFailureKiboDuelOptions(result));
			AudioManager.Play("Set_State_GamePlay_Qibo_Ring_PVP_Battle_Lose");
		}
	}

	private void CheckclearPage()
	{
		if (UIManager.GetPage("PageFailureKiboDuel") != null)
		{
			UIManager.Close("PageFailureKiboDuel");
		}
		AzurWorld.SettlementMgr.Cancel();
	}

	private EKiboArenaResult CheckIsWin()
	{
		EKiboArenaResult result = EKiboArenaResult.Win;
		switch (AzurWorld.KiboDuelArenaMgr.KiboDuelArenaResultInfo.result)
		{
		case KiboDuelFinType.KiboDuelFinDraw:
			result = EKiboArenaResult.Draw;
			break;
		case KiboDuelFinType.KiboDuelFinCamp1Win:
			result = ((AzurWorld.KiboDuelSystemMgr.playerCampType == ECampType.Blue) ? EKiboArenaResult.Win : EKiboArenaResult.Lose);
			break;
		case KiboDuelFinType.KiboDuelFinCamp2Win:
			result = ((AzurWorld.KiboDuelSystemMgr.playerCampType == ECampType.Red) ? EKiboArenaResult.Win : EKiboArenaResult.Lose);
			break;
		}
		return result;
	}

	public void SetExitComplete()
	{
		m_ExitComplete = true;
	}

	private void OnCSProtoArenaRestartConfirm(int errorCode, CSKiboDuelArenaRestartConfirm arg2)
	{
		if (arg2.retCode != 0)
		{
			if (UIManager.IsPageShowed("PageKiboDuelReStartWaiting"))
			{
				UIManager.Close("PageKiboDuelReStartWaiting");
			}
			if (arg2.retCode == 10005)
			{
				AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("ui_kiboDuel_77"));
				AzurWorld.KiboDuelArenaMgr.SetEnemyLeave(isEnemyLeave: true);
			}
		}
	}

	private void OnSCProtoArenaRestartConfirm(int errorCode, CSKiboDuelArenaRestartConfirm arg2)
	{
		switch (arg2.op)
		{
		case CSKiboDuelArenaRestartConfirm.ConfirmOp.Invite:
		{
			foreach (KiboDuelPVPPlayerInfo playerInfo in AzurWorld.KiboDuelArenaMgr.playerInfos)
			{
				if (playerInfo.playerId != AzurWorld.playerMgr.myPlayerId)
				{
					AzurWorld.KiboArenaSystemMgr.OnAcceptKiboDuelPvpReStart((int)playerInfo.playerId, playerInfo.name);
				}
			}
			break;
		}
		case CSKiboDuelArenaRestartConfirm.ConfirmOp.Reject:
			if (UIManager.GetPage("PageKiboDuelReStartWaiting") is PageKiboDuelReStartWaiting { showMode: var showMode })
			{
				switch (showMode)
				{
				case 1:
					AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("ui_kiboDuel_76"));
					break;
				case 2:
					AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("ui_kiboDuel_75"));
					break;
				}
				UIManager.Close("PageKiboDuelReStartWaiting");
			}
			break;
		}
	}

	public override bool CanTransition()
	{
		return false;
	}
}
