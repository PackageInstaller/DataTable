using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPlayableTypeTable : TDBaseTable<TDPlayableTypeTable, TDPlayableType, int>
{
	private HashSet<int> m_PlayableFunctionMutexes = new HashSet<int>();

	protected override string tableName => "playable_type";

	protected override string fingerprint => "d2887b5288d4fb2ab0cde7489d3434f1";

	public bool IsPlayableFunctionMutex(int functionMutexId)
	{
		return m_PlayableFunctionMutexes.Contains(functionMutexId);
	}

	protected override void ClearExtend()
	{
		m_PlayableFunctionMutexes.Clear();
	}

	protected override void CompleteRowAdd(TDPlayableType tdData)
	{
		if (tdData.functionMutexId > 0 && tdData.functionMutexId != 10007)
		{
			m_PlayableFunctionMutexes.Add(tdData.functionMutexId);
		}
	}

	protected override TDPlayableType OnGenData(TDPlayableType data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(14)
		{
			{ "id", 0 },
			{ "condition", 1 },
			{ "isForbidFly", 2 },
			{ "isForbidMount", 3 },
			{ "canRestart", 4 },
			{ "range", 5 },
			{ "bgm", 6 },
			{ "endBgm", 7 },
			{ "cost", 8 },
			{ "trackType", 9 },
			{ "isForbidSpeedCheck", 10 },
			{ "guide_interact", 11 },
			{ "functionMutexId", 12 },
			{ "isShowOnMap", 13 }
		};
	}
}
