using System.Collections.Generic;
using Protocal.Cs;

namespace Lens.Gameplay.Scenario;

public sealed class ScenarioActivityData
{
	internal List<GrowUpFinalWinStartList> CompletedStartingsStorage;

	internal List<int> AssistCharacterUnlocksStorage;

	internal Dictionary<int, int> ExcultivationLevelsStorage;

	internal Dictionary<int, EndBookSave> EndBookSavesStorage;

	internal bool EndBookConfigInitialized;

	public int StartingId { get; internal set; }

	public int CurTrainStage { get; internal set; }

	public bool HasStartingId { get; internal set; }

	public IReadOnlyList<GrowUpFinalWinStartList> CompletedStartings => CompletedStartingsStorage;

	public IReadOnlyList<int> AssistCharacterUnlocks => AssistCharacterUnlocksStorage;

	public IReadOnlyDictionary<int, int> ExcultivationLevels => ExcultivationLevelsStorage;

	public IReadOnlyDictionary<int, EndBookSave> EndBookSaves => EndBookSavesStorage;

	public ScenarioAccumCondData CondAccumData { get; } = new ScenarioAccumCondData();
}
