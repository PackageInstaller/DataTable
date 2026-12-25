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
		actor?._0024UTb();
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

	private void HandleInSouShenCardBattle(BattleActorInfo p1)
	{
		if (Singleton<BattleWithdrawManager>.Instance.isWithdrawing)
		{
			HandleInNormalBattle(p1);
			return;
		}
		if (BattleStaticVar.ActiveTeamControllerId != BattleStaticVar.hostTeamControllerId)
		{
			HandleInNormalBattle(p1);
			return;
		}
		if (isForceActiveInSouShen)
		{
			HandleInNormalBattle(p1);
			return;
		}
		Singleton<EventManager>.Instance._0024bOb(EventID.SouShenBattleRefreshFinishBtn);
		BattleUITask.GetUITask().RefreshAllHandCardData();
		if (p1 != null && p1._0024Hub())
		{
			BattleUITask uITask = BattleUITask.GetUITask();
			uITask.SetSouShenUI(BattleCardUIMask.None, p2: true);
			uITask.SetSouShenUI(BattleCardUIMask.HandUI | BattleCardUIMask.CardHistoryBtn, p2: true);
			BattleCardGameHelper.SetSkipNextActorActiveProcess(p1: false);
			BattleUITask.GetUITask().SetCommonButtonState(BattleUILayoutEnum.SouShenHandCard);
			if (BattleCardGameHelper.HasCanDoActionsInSouShen())
			{
				End();
			}
			else
			{
				MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(p1.RawLocation, p2: false, p3: false, End);
			}
		}
		else if (!BattleCardGameHelper.CanPlayCardOrRefinerSkill())
		{
			BattleCardGameHelper.SetSkipNextActorActiveProcess(p1: false);
			HandleInNormalBattle(p1);
		}
		else if (BattleCardGameHelper.IsNeedSkipActorActive() && BattleStaticVar.ActiveTeamControllerId == BattleStaticVar.hostTeamControllerId)
		{
			if (p1 == null)
			{
				End();
				return;
			}
			if (BattleCardGameHelper.PlayerHasCanMoveActorsInSouShen())
			{
				BattleCardGameHelper.SetSkipNextActorActiveProcess(p1: false);
				End();
				return;
			}
			BattleUITask uITask2 = BattleUITask.GetUITask();
			uITask2.SetSouShenUI(BattleCardUIMask.None, p2: true);
			uITask2.SetSouShenUI(BattleCardUIMask.HandUI | BattleCardUIMask.CardHistoryBtn, p2: true);
			BattleUITask.GetUITask().SetCommonButtonState(BattleUILayoutEnum.SouShenHandCard);
			if (BattleCardGameHelper.HasCanDoActionsInSouShen())
			{
				End();
			}
			else
			{
				MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(p1.RawLocation, p2: false, p3: false, End);
			}
		}
		else
		{
			HandleInNormalBattle(p1);
		}
	}

	private void HandleInNormalBattle(BattleActorInfo p1)
	{
		if (p1 == null)
		{
			if (MonoSingleton<BattleSceneCameraManager>.Instance.GetGrid2DByScreenPosition(new Vector2((float)Screen.width / 2f, (float)Screen.height / 2f), out var p2))
			{
				List<BattleActorInfo> allActorByTeam = BattleActorInfoManager.Instance.GetAllActorByTeam(TeamUtility.GetHostTeam());
				int num = -1;
				Grid2D p3 = default;
				for (int i = 0; i < allActorByTeam.Count; i++)
				{
					BattleActorInfo battleActorInfo = allActorByTeam.get_Item(i);
					if (battleActorInfo._0024Dub() && battleActorInfo._0024dub() && !battleActorInfo._0024Eub() && (num < 0 || Grid2D._0024gFb(battleActorInfo.Location, p2) < Grid2D._0024gFb(p3, p2)))
					{
						num = battleActorInfo.ActorId;
						p3 = battleActorInfo.Location;
					}
				}
				if (num > 0)
				{
					p1 = BattleActorInfoManager.Instance.GetActor(num);
				}
			}
		}
		else if (!p1.IsVisible)
		{
			End();
			return;
		}
		float p4 = 0.01f;
		if (!Singleton<BattleManager>.Instance.mainBattle._0024CyA())
		{
			Singleton<BattleModeHandler>.Instance.Reset();
			if (p1 != null)
			{
				p4 = ProcessNormal(p1);
				Singleton<EventManager>.Instance._0024BOb(EventID.BattleActorSelect, p1.ActorId);
			}
			else
			{
				Debug.LogError("ActionProcessDefaultActionActorActive m_actor == null");
			}
		}
		DelayEnd(p4);
	}

	private float ProcessNormal(BattleActorInfo p1)
	{
		bool flag = TeamUtility.IsHostTeamActor(p1);
		bool needAnnounceSound = isNeedAnnounceSound;
		bool isCanActiveActor = CheckIsCanActiveActor(p1);
		Action action = () =>
		{
			if (isCanActiveActor)
			{
				if (BattleStaticVar.isPlayerTurnEnd)
				{
					ActorActionEnd(p1);
				}
				else
				{
					Singleton<BattleModeHandler>.Instance.SetUIState2MoveActor(p1, isNeedAnnounce, needAnnounceSound, 0);
				}
			}
		};
		float result;
		if (!IsNeedCameraFocus(p1))
		{
			result = 0f;
			action();
		}
		else
		{
			result = MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(p1.RawLocation, !flag, isCameraImmediately, action);
		}
		return result;
	}

	private bool CheckIsCanActiveActor(BattleActorInfo p1)
	{
		BattleTeamBase activeTeam = BattleStaticVar.activeTeam;
		if (p1.BattleActor._0024xhC(FightLogicFlag.FightLogicFlag_OutOfControl))
		{
			return false;
		}
		if (p1._0024eub() || activeTeam == null || (activeTeam._0024Bvb() && !activeTeam._0024biA()) || !ControllerUtility.HasControllerPermission(p1) || BattleLocalManager.Instance.IsReplaying)
		{
			return false;
		}
		return true;
	}

	private void ActorActionEnd(BattleActorInfo p1)
	{
		if (p1 != null && GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext && Singleton<BattleManager>.Instance.mainBattle._0024AxA(p1.ControllerId, p1.ActorId))
		{
			Singleton<BattleModeHandler>.Instance.ActionEnd();
			SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(p1.ActorId);
			if (sceneActor != null)
			{
				sceneActor.SaveActorCurrentDir();
			}
			projectUPlayerContext.ManualActionCtxMakeWait(p1.ControllerId, p1.ActorId, p1.RawLocation, p4: false, out var _);
		}
	}

	private bool IsNeedCameraFocus(BattleActorInfo p1)
	{
		if (p1.BattleActor._0024gJC())
		{
			return false;
		}
		if (p1._0024mub(FightLogicFlag.FightLogicFlag_BanCameraFocusActiveActor))
		{
			return false;
		}
		if (!p1.IsVisible)
		{
			return false;
		}
		return true;
	}
}
