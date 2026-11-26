using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDJourneyTask
{
	public int rowOffset;

	public int id => TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetInstance().GetInt(rowOffset, 0);

	public int order => TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetInstance().GetInt(rowOffset, 1);

	public int tabId => TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetInstance().GetInt(rowOffset, 2);

	public string unlockCondition => TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString unlockConditionVStr => TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetInstance().GetVString(rowOffset, 3);

	public LangString unlockDesc => Singleton<TableMgr>.Instance.GetLangStr("journey_task", TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetInstance().GetVString(rowOffset, 4));

	public LangString unlockDescNum => Singleton<TableMgr>.Instance.GetLangStr("journey_task", TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetInstance().GetVString(rowOffset, 5));

	public int isFirstTask => TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetInstance().GetInt(rowOffset, 6);

	public int nextTask => TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetInstance().GetInt(rowOffset, 7);

	public int taskType => TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetInstance().GetInt(rowOffset, 8);

	public int needCompleteNum => TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetInstance().GetInt(rowOffset, 9);

	public int isPetPic => TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetInstance().GetInt(rowOffset, 10);

	public int chapterTitle => TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetInstance().GetInt(rowOffset, 11);

	public LangString chapterTitleDesc => Singleton<TableMgr>.Instance.GetLangStr("journey_task", TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetInstance().GetVString(rowOffset, 12));

	public LangString title => Singleton<TableMgr>.Instance.GetLangStr("journey_task", TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetInstance().GetVString(rowOffset, 13));

	public int isRecommend => TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetInstance().GetInt(rowOffset, 14);

	public string[] pic => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetInstance().GetVString(rowOffset, 15));

	public List<int> param => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetInstance().GetVString(rowOffset, 16));

	public string taskReward => TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetInstance().GetVString(rowOffset, 17).value;

	public VString taskRewardVStr => TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetInstance().GetVString(rowOffset, 17);

	public int guides_jumpid => TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetInstance().GetInt(rowOffset, 18);

	public static bool operator ==(TDJourneyTask left, TDJourneyTask right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDJourneyTask left, TDJourneyTask right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDJourneyTask? left, TDJourneyTask? right)
	{
		if (left.HasValue ^ right.HasValue)
		{
			if (!left.HasValue)
			{
				return right.Value.rowOffset == 0;
			}
			return left.Value.rowOffset == 0;
		}
		return left.GetValueOrDefault() == right.GetValueOrDefault();
	}

	public static bool operator !=(TDJourneyTask? left, TDJourneyTask? right)
	{
		return !(left == right);
	}
}
