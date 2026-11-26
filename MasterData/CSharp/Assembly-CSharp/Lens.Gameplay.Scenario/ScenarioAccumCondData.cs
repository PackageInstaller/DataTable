using System.Collections.Generic;

namespace Lens.Gameplay.Scenario;

public sealed class ScenarioAccumCondData
{
	public Dictionary<int, int> TrainCounts { get; } = new Dictionary<int, int>();

	public int RestCount { get; internal set; }

	public int EventStepCount { get; internal set; }

	public int TrainStamina { get; internal set; }

	public Dictionary<EScenarioMoneyObtainType, int> EventMoneys { get; } = new Dictionary<EScenarioMoneyObtainType, int>();

	internal void Clear()
	{
		TrainCounts.Clear();
		RestCount = 0;
		EventStepCount = 0;
		TrainStamina = 0;
		EventMoneys.Clear();
	}
}
