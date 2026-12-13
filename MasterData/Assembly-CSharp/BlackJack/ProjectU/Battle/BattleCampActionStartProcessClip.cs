using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleCampActionStartProcessClip : ActionProcessClip
{
	private bool m_isWaitHandle;

	private bool m_isSwitchTurn;

	public override void OnRelease()
	{
		base.OnRelease();
		m_isWaitHandle = false;
	}

	protected override void OnStartClip()
	{
		if (Singleton<BattleManager>.Instance.isSkipBattle)
		{
			End();
			return;
		}
		int curTurnNum = BattleStaticVar.curTurnNum;
		BattleStaticVar.curTurnNum = Singleton<BattleManager>.Instance.mainBattle._0024izC() + 1;
		m_isSwitchTurn = curTurnNum != BattleStaticVar.curTurnNum;
		ActionProcessBattleCampActionStart actionProcessBattleCampActionStart = m_actionProcess as ActionProcessBattleCampActionStart;
		BattleCamp battleCamp = actionProcessBattleCampActionStart.m_battleCamp;
		HandleCampActionStarting(battleCamp);
		BattleStaticVar.activeCamp = actionProcessBattleCampActionStart.m_battleCamp;
		if (BattleStaticVar.isSkippingBattlePerformance)
		{
			Singleton<EventManager>.Instance._0024xNb<BattleCamp, bool, bool, Action>(EventID.BattleMessage_CampActionStarting, battleCamp, _1: false, m_isSwitchTurn, null);
			End();
			return;
		}
		int trunCount = 1;
		if (Singleton<BattleManager>.Instance.curBattleState != null && Singleton<BattleManager>.Instance.curBattleState.battleInstance != null)
		{
			trunCount = Singleton<BattleManager>.Instance.curBattleState.battleInstance._0024izC() + 1;
		}
		Singleton<EventManager>.Instance._0024xNb<BattleCamp, bool, bool, Action>(EventID.BattleMessage_CampActionStarting, battleCamp, _1: true, m_isSwitchTurn, () =>
		{
			Singleton<EventManager>.Instance._0024wNb(EventID.Battle_TeamActiveChangePerfromOver, trunCount, (int)battleCamp);
			TryHandleTeamActiveEnd();
		});
		if (m_isSwitchTurn && trunCount > 1)
		{
			bool flag = DeviceInfoRatingHelper._0024mNb() && Singleton<BattleManager>.Instance.NeedUnloadUnusedRes();
			if ((trunCount > 1 && trunCount % 4 == 0) | flag)
			{
				Singleton<BattleManager>.Instance.UnLoadUnusedResInBattle();
			}
		}
	}

	private bool CheckBlocked()
	{
		if (Singleton<BattleManager>.Instance.curBattleState is MainBattleState mainBattleState)
		{
			return mainBattleState.isBlockedByTeamActive;
		}
		return false;
	}

	private void TryHandleTeamActiveEnd()
	{
		if (CheckBlocked())
		{
			m_isWaitHandle = true;
		}
		else
		{
			End();
		}
	}

	private void HandleCampActionStarting(BattleCamp _1)
	{
		BattleStaticVar.isPlayerTurnEnd = false;
		if (BattleSceneActorManager.Instance == null || !Singleton<BattleManager>.HasInstance || Singleton<BattleManager>.Instance.mainBattle == null)
		{
			return;
		}
		BattleRuleType battleRule = Singleton<BattleManager>.Instance.mainBattle._0024gdd().BattleRule;
		if (battleRule == BattleRuleType.BattleRuleType_Rotation || battleRule == BattleRuleType.BattleRuleType_RotationTeamAFirst || battleRule == BattleRuleType.BattleRuleType_RotationTeamBFirst)
		{
			if (m_isSwitchTurn)
			{
				BattleSceneActorManager.Instance.RevertAllActorActionState(_1);
			}
		}
		else
		{
			BattleSceneActorManager.Instance.RevertAllActorActionState(_1);
		}
	}

	protected override void OnUpdate(float _1)
	{
		if (m_isWaitHandle && isStart && !CheckBlocked())
		{
			End();
		}
	}

	protected override void OnEndClip()
	{
		EightDiagramUtils.TryAddEightDiagramTipProcessClip();
	}
}
