using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Framework;

namespace Lens.Gameplay.Scenario;

public class ScenarioEndlessSave : IClass
{
	public int ArchiveId;

	public int ActivityId;

	public ulong FinalScore;

	public int EndingId;

	public int SaveTime;

	public int StartingId;

	public readonly List<TrainEndlessAttrSave> Attributes = new List<TrainEndlessAttrSave>(8);

	public readonly Dictionary<int, TrainEndlessAttrSave> AttributeDic = new Dictionary<int, TrainEndlessAttrSave>(8);

	public readonly Dictionary<int, int> Skills = new Dictionary<int, int>();

	public readonly Dictionary<int, CulAssistCharData> AssistCharDic = new Dictionary<int, CulAssistCharData>();

	private int _rank;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		ArchiveId = 0;
		ActivityId = 0;
		FinalScore = 0uL;
		EndingId = 0;
		SaveTime = 0;
		StartingId = 0;
		Attributes.Clear();
		AttributeDic.Clear();
		Skills.Clear();
		AssistCharDic.Clear();
		_rank = 0;
	}

	public int GetRank()
	{
		if (_rank != 0)
		{
			return _rank;
		}
		int num = 0;
		foreach (KeyValuePair<int, TDGameEventsCulFinalrecord> item in TDBaseTable<TDGameEventsCulFinalrecordTable, TDGameEventsCulFinalrecord, int>.GetInstance())
		{
			if (item.Value.activityid == ActivityId && FinalScore >= (ulong)item.Value.needScore && item.Value.rating > num)
			{
				num = item.Value.rating;
			}
		}
		_rank = num;
		return _rank;
	}
}
