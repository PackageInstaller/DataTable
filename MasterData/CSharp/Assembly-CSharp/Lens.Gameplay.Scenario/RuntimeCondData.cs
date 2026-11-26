using System.Collections.Generic;
using Protocal.Cs;

namespace Lens.Gameplay.Scenario;

public sealed class RuntimeCondData
{
	public Dictionary<int, int> TrainCounts { get; } = new Dictionary<int, int>();

	public int RestCount { get; private set; }

	public int TrainStamina { get; private set; }

	public Dictionary<EScenarioMoneyObtainType, int> EventMoneys { get; } = new Dictionary<EScenarioMoneyObtainType, int>();

	public Dictionary<int, int> EffectCounts { get; } = new Dictionary<int, int>();

	public Dictionary<EScenarioMoneySpendType, Dictionary<int, int>> SpendMoneys { get; } = new Dictionary<EScenarioMoneySpendType, Dictionary<int, int>>();

	public void Refresh(GrowUpCondRoundData data)
	{
		Clear();
		if (data == null)
		{
			return;
		}
		foreach (GrowUpCondKV trainCount in data.trainCounts)
		{
			if (trainCount != null)
			{
				TrainCounts.set_Item((int)trainCount.key, (int)trainCount.value);
			}
		}
		RestCount = (int)data.restCount;
		TrainStamina = (int)data.trainStamina;
		foreach (GrowUpCondKV eventMoney in data.eventMoneys)
		{
			if (eventMoney != null)
			{
				EventMoneys.set_Item((EScenarioMoneyObtainType)eventMoney.key, (int)eventMoney.value);
			}
		}
		foreach (GrowUpCondKV effectCount in data.effectCounts)
		{
			if (effectCount != null)
			{
				EffectCounts.set_Item((int)effectCount.key, (int)effectCount.value);
			}
		}
		foreach (GrowUpCondKKV spendMoney in data.spendMoneys)
		{
			if (spendMoney != null)
			{
				EScenarioMoneySpendType key = (EScenarioMoneySpendType)spendMoney.key1;
				if (!SpendMoneys.TryGetValue(key, out var value))
				{
					value = new Dictionary<int, int>();
					SpendMoneys.Add(key, value);
				}
				value.set_Item((int)spendMoney.key2, (int)spendMoney.value);
			}
		}
	}

	public void Clear()
	{
		TrainCounts.Clear();
		RestCount = 0;
		TrainStamina = 0;
		EventMoneys.Clear();
		EffectCounts.Clear();
		SpendMoneys.Clear();
	}
}
