using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Scenario;

public class PerfectModifier : ITrainModifier
{
	public void Apply(TrainModifierContext ctx)
	{
		RuntimeData runtimeData = AzurWorld.scenarioManager.RuntimeData;
		if (!runtimeData.trainOptionAssits.TryGetValue(ctx.preTrainID, out var value))
		{
			return;
		}
		uint[] array = value;
		for (int i = 0; i < array.Length; i++)
		{
			int key = (int)array[i];
			runtimeData.assistCharData.TryGetValue(key, out var value2);
			if (value2.isBondTrain)
			{
				TDGameEventsCul data = TDBaseTable<TDGameEventsCulTable, TDGameEventsCul, int>.GetData(AzurWorld.scenarioManager.RuntimeData.ActivityID);
				if (data != null)
				{
					ctx.trainingData.SetPerfectModify(data.greatSuccessModifier);
				}
			}
		}
	}
}
