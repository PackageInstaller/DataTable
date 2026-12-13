using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.Battle;

public class BattleResultPeakArenaQuit : BattleResultBase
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
}
