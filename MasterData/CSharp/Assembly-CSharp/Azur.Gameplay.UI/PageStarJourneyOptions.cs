using Azur.Gameplay.Table;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.UI;

public class PageStarJourneyOptions : UIOptions
{
	public int journeyTargetId = -1;

	public void GetAllParam(out int _tabId, out int _chapterId)
	{
		_tabId = -1;
		_chapterId = -1;
		int journeyIdByTargetId = StoreManager.GetStore<JourneyStore>().GetJourneyIdByTargetId(journeyTargetId);
		if (TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetInstance().HasKey(journeyIdByTargetId))
		{
			TDJourneyTask data = TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetData(journeyIdByTargetId);
			_tabId = data.tabId;
			_chapterId = data.chapterTitle;
		}
	}

	public override void OnReset()
	{
		base.OnReset();
	}
}
