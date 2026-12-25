using BlackJack.BJFramework.Runtime.PlayerContext;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class CaveRaidProcesserChapterGroup : CaveRaidProcesser
{
	public CaveRaidInfo info;

	private CaveRaidProcesserChapter m_chapterProcesser;

	protected override void OnStart()
	{
		StartCurIndex();
	}

	public bool StartCurIndex()
	{
		m_chapterProcesser = null;
		if (PlayerContextBase.GetInstance() is ProjectUPlayerContext projectUPlayerContext)
		{
			int p = projectUPlayerContext.GamePlayer._0024mzd();
			bool p2 = m_context.collection != null && m_context.collection.isWin;
			if (info.TryGetChapterByIndex(p, p2, out var p3, out var p4, out m_context.needShowBattleReward))
			{
				uiTask.RefreshChapter(p3, p4);
				m_chapterProcesser = new CaveRaidProcesserChapter();
				m_chapterProcesser.nodeIndex = p4;
				m_chapterProcesser.chapterInfo = p3;
				m_chapterProcesser.Start(m_context, OnChapterProcesserEnd);
				return true;
			}
		}
		return false;
	}

	private void OnChapterProcesserEnd()
	{
		if (!StartCurIndex())
		{
			End();
		}
	}

	protected override void OnContinue(object p1)
	{
		if (m_chapterProcesser != null)
		{
			m_chapterProcesser.Continue(p1);
		}
	}
}
