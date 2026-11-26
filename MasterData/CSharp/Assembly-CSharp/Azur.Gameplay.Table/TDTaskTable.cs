using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDTaskTable : TDBaseTable<TDTaskTable, TDTask, int>
{
	private HashSet<int> m_IdHashSet = new HashSet<int>();

	private Dictionary<int, bool> m_TaskCanRepeatGet = new Dictionary<int, bool>();

	private Dictionary<int, List<List<string>>> m_BeforCondition = new Dictionary<int, List<List<string>>>();

	protected override string tableName => "task";

	protected override string fingerprint => "876359d416f60a69d7e834bbdc8cb000";

	public static bool IsHasTask(int id)
	{
		return TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().m_IdHashSet.Contains(id);
	}

	public static bool GetTaskCanRepeat(int id)
	{
		if (TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().m_TaskCanRepeatGet.ContainsKey(id))
		{
			return TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().m_TaskCanRepeatGet.get_Item(id);
		}
		return false;
	}

	public static List<List<string>> GetBeforCondition(int id)
	{
		if (TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().m_BeforCondition.ContainsKey(id))
		{
			return TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().m_BeforCondition.get_Item(id);
		}
		return null;
	}

	protected override void ClearExtend()
	{
		m_IdHashSet.Clear();
		m_TaskCanRepeatGet.Clear();
		m_BeforCondition.Clear();
	}

	protected override void CompleteRowAdd(TDTask tdData)
	{
		int id = tdData.id;
		int canRepeat = tdData.canRepeat;
		if (!m_IdHashSet.Contains(id))
		{
			m_IdHashSet.Add(id);
		}
		if (!m_TaskCanRepeatGet.ContainsKey(id))
		{
			m_TaskCanRepeatGet.set_Item(id, canRepeat == 1);
		}
		if (!m_BeforCondition.ContainsKey(id))
		{
			m_BeforCondition.set_Item(id, tdData.GetUnlockCondition());
		}
	}

	public static void InitData()
	{
		if (TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().m_IdHashSet.Count <= 0)
		{
			TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().EnsureDataParsed();
		}
	}

	protected override TDTask OnGenData(TDTask data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(17)
		{
			{ "id", 0 },
			{ "type", 1 },
			{ "tabType", 2 },
			{ "unlockcondition", 3 },
			{ "filter", 4 },
			{ "autoAccept", 5 },
			{ "newShow", 6 },
			{ "canRepeat", 7 },
			{ "name", 8 },
			{ "desc", 9 },
			{ "taskReward", 10 },
			{ "pic", 11 },
			{ "worldShow", 12 },
			{ "mapShow", 13 },
			{ "levelParameter", 14 },
			{ "difficultIndex", 15 },
			{ "isReviewMode_tishen", 16 }
		};
	}
}
