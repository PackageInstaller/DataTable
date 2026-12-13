using System;

namespace BlackJack.ProjectU.Battle;

public class BattleResultRecordReplay : BattleResultLocal
{
	private Action<BattleReplayContext> m_actionOnResultEnd;

	private BattleReplayContext m_replayContext;

	protected override int sectionId => 0;

	public BattleResultRecordReplay(BattleReplayContext _1)
	{
		m_replayContext = _1;
		m_actionOnResultEnd = m_replayContext.actionOnBattleEndCustom;
	}

	protected override void OnHandleLose()
	{
		NotifyEnd();
	}

	protected override void OnHandleWin()
	{
		NotifyEnd();
	}

	protected override void OnHandleReturn()
	{
		if (m_replayContext != null && m_replayContext.reportSource == 11)
		{
			NotifyEnd();
		}
		else
		{
			base.OnHandleReturn();
		}
	}

	private void NotifyEnd()
	{
		if (m_actionOnResultEnd != null)
		{
			m_actionOnResultEnd(m_replayContext);
		}
	}
}
