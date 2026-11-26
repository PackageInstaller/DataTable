using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDJourneyTaskTable : TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>
{
	private Dictionary<int, TDJourneyTask> m_AllDataDict;

	protected override string tableName => "journey_task";

	protected override string fingerprint => "3800dd2e05be0a43a89f8b7171f9e29f";

	protected override void ClearExtend()
	{
		base.ClearExtend();
		m_AllDataDict?.Clear();
		m_AllDataDict = null;
	}

	protected override TDJourneyTask OnGenData(TDJourneyTask data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(19)
		{
			{ "id", 0 },
			{ "order", 1 },
			{ "tabId", 2 },
			{ "unlockCondition", 3 },
			{ "unlockDesc", 4 },
			{ "unlockDescNum", 5 },
			{ "isFirstTask", 6 },
			{ "nextTask", 7 },
			{ "taskType", 8 },
			{ "needCompleteNum", 9 },
			{ "isPetPic", 10 },
			{ "chapterTitle", 11 },
			{ "chapterTitleDesc", 12 },
			{ "title", 13 },
			{ "isRecommend", 14 },
			{ "pic", 15 },
			{ "param", 16 },
			{ "taskReward", 17 },
			{ "guides_jumpid", 18 }
		};
	}
}
