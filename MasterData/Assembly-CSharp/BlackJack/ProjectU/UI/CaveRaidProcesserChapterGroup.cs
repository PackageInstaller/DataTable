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
			int num = projectUPlayerContext.GamePlayer._0024aTd();
			bool flag = m_context.collection != null && m_context.collection.isWin;
			if (info.TryGetChapterByIndex(num, flag, out var , out var _2, out m_context.needShowBattleReward))
			{
				uiTask.RefreshChapter(, _2);
				m_chapterProcesser = new CaveRaidProcesserChapter();
				m_chapterProcesser.nodeIndex = _2;
				m_chapterProcesser.chapterInfo = ;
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

	protected override void OnContinue(object _1)
	{
		if (m_chapterProcesser != null)
		{
			m_chapterProcesser.Continue(_1);
		}
	}
}
