using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.UI;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class DefaultActionActorActiveProcessClip : ProcessClip
{
	public int actorId;

	public bool isNeedAnnounce = true;

	public bool isNeedAnnounceSound = true;

	public bool isCameraImmediately;

	public bool isForceActiveInSouShen;

	public override void OnRelease()
	{
		base.OnRelease();
		isCameraImmediately = false;
		isNeedAnnounceSound = true;
		isNeedAnnounce = true;
		isForceActiveInSouShen = false;
	}

	protected override void OnEndClip()
	{
		base.OnEndClip();
		if (!isInstant && !Singleton<BattleWithdrawManager>.Instance.isWithdrawing && MonoSingleton<WithDrawSnapShotLocalDataManager>.Instance.IsNeedSave() && BattleStaticVar.ActiveTeamControllerId == BattleStaticVar.hostTeamControllerId && !BattleStaticVar.isOnlineBattle && !Singleton<BattleManager>.Instance.isReportReplay)
		{
			Singleton<BattleManager>.Instance.AddEndClip(CaptureSnapShotProcessClip.Create());
		}
		Singleton<BattleManager>.Instance.ReleaseResMemoryIfNeed();
	}

	protected override void OnStartClip()
	{
		BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(actorId);
		if (BattleAutoCastSkillManager.IsInAutoPlaying())
		{
			End();
			Singleton<BattleAutoCastSkillManager>.Instance.Next();
			return;
		}
		actor?._0024ntb();
		if (isInstant)
		{
			End();
		}
		else if (BattleCardGameHelper.IsCardGame())
		{
			HandleInSouShenCardBattle(actor);
		}
		else
		{
			HandleInNormalBattle(actor);
		}
	}

	private void HandleInSouShenCardBattle(BattleActorInfo _1)
	{
		if (Singleton<BattleWithdrawManager>.Instance.isWithdrawing)
		{
			HandleInNormalBattle(_1);
			return;
		}
		if (BattleStaticVar.ActiveTeamControllerId != BattleStaticVar.hostTeamControllerId)
		{
			HandleInNormalBattle(_1);
			return;
		}
		if (isForceActiveInSouShen)
		{
			HandleInNormalBattle(_1);
			return;
		}
		Singleton<EventManager>.Instance._0024vNb(EventID.SouShenBattleRefreshFinishBtn);
		BattleUITask.GetUITask().RefreshAllHandCardData();
		if (_1 != null && _1._0024aTb())
		{
			BattleUITask uITask = BattleUITask.GetUITask();
			uITask.SetSouShenUI(BattleCardUIMask.None, true);
			uITask.SetSouShenUI(BattleCardUIMask.HandUI | BattleCardUIMask.CardHistoryBtn, true);
			BattleCardGameHelper.SetSkipNextActorActiveProcess(_1: false);
			BattleUITask.GetUITask().SetCommonButtonState(BattleUILayoutEnum.SouShenHandCard);
			if (BattleCardGameHelper.HasCanDoActionsInSouShen())
			{
				End();
			}
			else
			{
				MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(_1.RawLocation, _1: false, _1: false, End);
			}
		}
		else if (!BattleCardGameHelper.CanPlayCardOrRefinerSkill())
		{
			BattleCardGameHelper.SetSkipNextActorActiveProcess(_1: false);
			HandleInNormalBattle(_1);
		}
		else if (BattleCardGameHelper.IsNeedSkipActorActive() && BattleStaticVar.ActiveTeamControllerId == BattleStaticVar.hostTeamControllerId)
		{
			if (_1 == null)
			{
				End();
				return;
			}
			if (BattleCardGameHelper.PlayerHasCanMoveActorsInSouShen())
			{
				BattleCardGameHelper.SetSkipNextActorActiveProcess(_1: false);
				End();
				return;
			}
			BattleUITask uITask2 = BattleUITask.GetUITask();
			uITask2.SetSouShenUI(BattleCardUIMask.None, true);
			uITask2.SetSouShenUI(BattleCardUIMask.HandUI | BattleCardUIMask.CardHistoryBtn, true);
			BattleUITask.GetUITask().SetCommonButtonState(BattleUILayoutEnum.SouShenHandCard);
			if (BattleCardGameHelper.HasCanDoActionsInSouShen())
			{
				End();
			}
			else
			{
				MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(_1.RawLocation, _1: false, _1: false, End);
			}
		}
		else
		{
			HandleInNormalBattle(_1);
		}
	}

	private void HandleInNormalBattle(BattleActorInfo _1)
	{
		if (_1 == null)
		{
			if (MonoSingleton<BattleSceneCameraManager>.Instance.GetGrid2DByScreenPosition(new Vector2((float)Screen.width / 2f, (float)Screen.height / 2f), out var _2))
			{
				List<BattleActorInfo> allActorByTeam = BattleActorInfoManager.Instance.GetAllActorByTeam(TeamUtility.GetHostTeam());
				int num = -1;
				Grid2D grid2D = default;
				for (int i = 0; i < allActorByTeam.Count; i++)
				{
					BattleActorInfo battleActorInfo = allActorByTeam.get_Item(i);
					if (battleActorInfo._0024wtb() && battleActorInfo._0024Vtb() && !battleActorInfo._0024xtb() && (num < 0 || Grid2D._0024afb(battleActorInfo.Location, _2) < Grid2D._0024afb(grid2D, _2)))
					{
						num = battleActorInfo.ActorId;
						grid2D = battleActorInfo.Location;
					}
				}
				if (num > 0)
				{
					_1 = BattleActorInfoManager.Instance.GetActor(num);
				}
			}
		}
		else if (!_1.IsVisible)
		{
			End();
			return;
		}
		float num2 = 0.01f;
		if (!Singleton<BattleManager>.Instance.mainBattle._0024IXA())
		{
			Singleton<BattleModeHandler>.Instance.Reset();
			if (_1 != null)
			{
				num2 = ProcessNormal(_1);
				Singleton<EventManager>.Instance._0024VNb(EventID.BattleActorSelect, _1.ActorId);
			}
			else
			{
				Debug.LogError("ActionProcessDefaultActionActorActive m_actor == null");
			}
		}
		DelayEnd(num2);
	}

	private float ProcessNormal(BattleActorInfo _1)
	{
		bool flag = TeamUtility.IsHostTeamActor(_1);
		bool needAnnounceSound = isNeedAnnounceSound;
		bool isCanActiveActor = CheckIsCanActiveActor(_1);
		Action action = () =>
		{
			if (isCanActiveActor)
			{
				if (BattleStaticVar.isPlayerTurnEnd)
				{
					ActorActionEnd(_1);
				}
				else
				{
					Singleton<BattleModeHandler>.Instance.SetUIState2MoveActor(_1, isNeedAnnounce, needAnnounceSound, 0);
				}
			}
		};
		float result;
		if (!IsNeedCameraFocus(_1))
		{
			result = 0f;
			action();
		}
		else
		{
			result = MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(_1.RawLocation, !flag, isCameraImmediately, action);
		}
		return result;
	}

	private bool CheckIsCanActiveActor(BattleActorInfo _1)
	{
		BattleTeamBase activeTeam = BattleStaticVar.activeTeam;
		if (_1.BattleActor._0024bGC(FightLogicFlag.FightLogicFlag_OutOfControl))
		{
			return false;
		}
		if (_1._0024Wtb() || activeTeam == null || (activeTeam._0024uub() && !activeTeam._0024MHA()) || !ControllerUtility.HasControllerPermission(_1) || BattleLocalManager.Instance.IsReplaying)
		{
			return false;
		}
		return true;
	}

	private void ActorActionEnd(BattleActorInfo _1)
	{
		if (_1 != null && GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext && Singleton<BattleManager>.Instance.mainBattle._0024GWA(_1.ControllerId, _1.ActorId))
		{
			Singleton<BattleModeHandler>.Instance.ActionEnd();
			SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(_1.ActorId);
			if (sceneActor != null)
			{
				sceneActor.SaveActorCurrentDir();
			}
			projectUPlayerContext.ManualActionCtxMakeWait(_1.ControllerId, _1.ActorId, _1.RawLocation, _1: false, out var _);
		}
	}

	private bool IsNeedCameraFocus(BattleActorInfo _1)
	{
		if (_1.BattleActor._0024kIC())
		{
			return false;
		}
		if (_1._0024ETb(FightLogicFlag.FightLogicFlag_BanCameraFocusActiveActor))
		{
			return false;
		}
		if (!_1.IsVisible)
		{
			return false;
		}
		return true;
	}
}
