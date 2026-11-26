using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameEventsCulAssistlevelTable : TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>
{
	private Dictionary<(int id, int level), TDGameEventsCulAssistlevel> _cache;

	protected override string tableName => "game_events_cul_assistlevel";

	protected override string fingerprint => "aa84de6866375e28388ed4c811317ae2";

	public void EnsureCache()
	{
		if (_cache != null)
		{
			return;
		}
		EnsureDataParsed();
		_cache = new Dictionary<(int, int), TDGameEventsCulAssistlevel>(TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance().count);
		foreach (KeyValuePair<int, TDGameEventsCulAssistlevel> item in TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance())
		{
			TDGameEventsCulAssistlevel value = item.Value;
			_cache.set_Item((value.assisId, value.bondLevel), value);
		}
	}

	public TDGameEventsCulAssistlevel GetData(int id, int level)
	{
		EnsureCache();
		_cache.TryGetValue((id, level), out var value);
		return value;
	}

	public int GetLevel(int id, int bond)
	{
		EnsureCache();
		for (int i = 0; i < _cache.Count; i++)
		{
			TDGameEventsCulAssistlevel data = GetData(id, i);
			if (data == null)
			{
				return i - 1;
			}
			if (data.needPoints > bond)
			{
				return i;
			}
		}
		return 0;
	}

	protected override TDGameEventsCulAssistlevel OnGenData(TDGameEventsCulAssistlevel data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(22)
		{
			{ "Id", 0 },
			{ "assisId", 1 },
			{ "bondLevel", 2 },
			{ "needPoints", 3 },
			{ "effect", 4 },
			{ "name", 5 },
			{ "unlockdesc", 6 },
			{ "traindesc", 7 },
			{ "icon", 8 },
			{ "assistoriginid", 9 },
			{ "isflash", 10 },
			{ "desc", 11 },
			{ "storyId", 12 },
			{ "lvlupeffect", 13 },
			{ "assistTrainWeight", 14 },
			{ "assistTrainModifier", 15 },
			{ "bondTrainProbability", 16 },
			{ "bondTrainModifier", 17 },
			{ "assistTrainAdd", 18 },
			{ "assistmoodModifieradd", 19 },
			{ "assistStaminacost", 20 },
			{ "finalscore", 21 }
		};
	}
}
