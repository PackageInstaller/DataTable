using System.Collections.Generic;
using Lens.Framework;

namespace Lens.Gameplay.Scenario;

public sealed class GrowupActivitySaveData : IClass
{
	public int ActivityId;

	public int HistoryTrailStage;

	public int EndlessMaxScore;

	public int Permyriad;

	public int MaxWave;

	public bool IsRank;

	public int PredictPercent;

	public bool ShowRank;

	public readonly Dictionary<int, ScenarioEndlessSave> ArchiveDic = new Dictionary<int, ScenarioEndlessSave>(4);

	public readonly List<ScenarioEndlessSave> Archives = new List<ScenarioEndlessSave>();

	public readonly Dictionary<int, TrialDungeonSave> TrialDungeonData = new Dictionary<int, TrialDungeonSave>();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		ActivityId = 0;
		HistoryTrailStage = 0;
		EndlessMaxScore = 0;
		Permyriad = 0;
		MaxWave = 0;
		IsRank = false;
		PredictPercent = 0;
		ShowRank = false;
		ArchiveDic.Clear();
		Archives.Clear();
		TrialDungeonData.Clear();
	}
}
