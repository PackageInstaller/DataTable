using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Scenario;

public class StatusEffectModifier : ITrainModifier
{
	public void Apply(TrainModifierContext ctx)
	{
		foreach (KeyValuePair<int, GrowUpStatus> item in AzurWorld.scenarioManager.RuntimeData.GetGrowUpStatus)
		{
			TDGameEventsCulStatus data = TDBaseTable<TDGameEventsCulStatusTable, TDGameEventsCulStatus, int>.GetData(item.Key);
			if (!(data != null))
			{
				continue;
			}
			foreach (int item2 in data.effect)
			{
				AzurWorld.scenarioManager.EffectExcuter.Excute(ctx.trainingData, item2, item.Value.curCount);
			}
		}
	}
}
