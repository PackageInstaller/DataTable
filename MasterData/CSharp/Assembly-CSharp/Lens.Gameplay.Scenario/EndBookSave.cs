using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;

namespace Lens.Gameplay.Scenario;

public sealed class EndBookSave : IClass
{
	public int Id;

	public GrowUpEndStateType State;

	public ulong HistoryTopRating;

	public readonly List<CulAssistCharData> Chars = new List<CulAssistCharData>();

	public Dictionary<int, int> AttrDic = new Dictionary<int, int>();

	public List<TrialInfo> TrialInfos = new List<TrialInfo>();

	private int _rank;

	public int ActivityId { get; private set; }

	public int Currency { get; set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void InitializeAttributes(int activityId)
	{
		ActivityId = activityId;
		AttrDic.Clear();
		foreach (KeyValuePair<int, TDGameEventsCulAttr> item in TDBaseTable<TDGameEventsCulAttrTable, TDGameEventsCulAttr, int>.GetInstance())
		{
			if (item.Value.systemId == activityId)
			{
				int key = item.Key;
				AttrDic.set_Item(key, 0);
			}
		}
	}

	public bool GetIsLock()
	{
		return State != GrowUpEndStateType.GrowupEndComplete;
	}

	public int GetRank()
	{
		if (_rank == 0)
		{
			_rank = AzurWorld.scenarioManager.DataHelper.GetFinalRankByScore(ActivityId, HistoryTopRating);
		}
		return _rank;
	}

	public void OnReset()
	{
		Id = 0;
		State = GrowUpEndStateType.GrowupEndInvalid;
		HistoryTopRating = 0uL;
		ActivityId = 0;
		Currency = 0;
		Chars.Clear();
		AttrDic.Clear();
		TrialInfos?.Clear();
		_rank = 0;
	}
}
