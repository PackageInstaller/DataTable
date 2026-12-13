using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.Battle;

public class BattleResultPeakArenaWatchQuit : BattleResultBase
{
	protected bool m_isStartResult;

	protected override bool needHandleErrorCode => false;

	protected override bool canRetry => false;

	protected override void OnStartResult()
	{
		m_isStartResult = true;
		GameStaticVar.playerContext.m_replay = null;
		GameStaticVar.playerContext.SetGameSessionOperateProxy(null);
		GameStaticVar.playerContext.GamePlayer._0024RTd();
		CommonUtility.SetReconnectBattleId(0);
		HandleResult();
	}

	protected override void CollectBattleEndStepParam()
	{
		base.CollectBattleEndStepParam();
		m_battleEndStepParamMap.Add("isWatchBattle", true);
		m_battleEndStepParamMap.Add("ArenaKnockoutsGroupType", GetKnockoutGroup(m_record));
	}

	private ArenaKnockoutsGroupType GetKnockoutGroup(BattleRecord _1)
	{
		if (_1 == null || _1.m_playerFormationList.Count < 1)
		{
			return ArenaKnockoutsGroupType.GroupNone;
		}
		string userId = _1.m_playerFormationList.get_Item(0).m_playerInfo.UserId;
		return GameStaticVar.gamePlayer._0024OYd(userId, _1: true);
	}
}
