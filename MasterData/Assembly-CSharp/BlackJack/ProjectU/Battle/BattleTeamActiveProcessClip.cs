using System;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleTeamActiveProcessClip : ActionProcessClip
{
	private bool m_endTeamActiveEvent;

	private bool m_endCameraFocus;

	private bool m_endSaveSnapShot;

	public override void OnRelease()
	{
		base.OnRelease();
		m_endTeamActiveEvent = false;
		m_endCameraFocus = false;
		m_endSaveSnapShot = false;
	}

	protected override void OnStartClip()
	{
		if (!(m_actionProcess is ActionProcessTeamActive actionProcessTeamActive))
		{
			End();
			return;
		}
		BattleStaticVar.activeTeam = actionProcessTeamActive.m_team;
		BattleActorInfoManager.Instance.UpdateActorInfoPerTeam();
		if (Singleton<BattleManager>.Instance.isSkipBattle || BattleLocalManager.Instance.IsReplaying)
		{
			End();
			return;
		}
		Singleton<EventManager>.Instance._0024WNb<BattleTeamBase, bool, Action>(EventID.BattleEvent_BattleTeamActiving, actionProcessTeamActive.m_team, isInstant, EndTeamActiveEvent);
		if (!BattleCardGameHelper.IsCardGame() || !BattleStaticVar.activeTeam._0024VHA())
		{
			EndCameraFocus();
			return;
		}
		BattleActorInfo refinerActorInfo = BattleActorInfoManager.Instance.GetRefinerActorInfo(BattleStaticVar.activeTeam._0024oHA());
		if (refinerActorInfo != null)
		{
			if (BattleStaticVar.IsSouShenPVPTest)
			{
				Singleton<SouShenBattleClientManager>.Instance.SetActiveHandCardController(BattleStaticVar.activeTeam._0024oHA());
				BattleStaticVar.hostTeam = BattleStaticVar.activeTeam;
			}
			MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(refinerActorInfo.RawLocation, _1: true, _1: false, EndCameraFocus);
		}
		else
		{
			EndCameraFocus();
		}
	}

	private void EndTeamActiveEvent()
	{
		m_endTeamActiveEvent = true;
		TryEnd();
	}

	private void EndCameraFocus()
	{
		m_endCameraFocus = true;
		TrySaveSnapShot();
	}

	private void TrySaveSnapShot()
	{
		if (!BattleHelper._0024WUb() || BattleStaticVar.activeTeam._0024oHA() != BattleStaticVar.hostTeamControllerId)
		{
			m_endSaveSnapShot = true;
			TryEnd();
			return;
		}
		if (BattleStaticVar.curTurnNum == 1)
		{
			MonoSingleton<WithDrawSnapShotLocalDataManager>.Instance.DeleteAll();
		}
		OnSaveSnapShotEnd();
	}

	private void OnSaveSnapShotEnd()
	{
		m_endSaveSnapShot = true;
		TryEnd();
	}

	private void TryEnd()
	{
		if (m_endCameraFocus && m_endTeamActiveEvent && m_endSaveSnapShot)
		{
			End();
		}
	}

	protected override void OnEndClip()
	{
		if (BattleStaticVar.ActiveTeamControllerId == BattleStaticVar.hostTeamControllerId)
		{
			MonoSingleton<WithDrawSnapShotLocalDataManager>.Instance.ResetSaveState();
		}
	}
}
