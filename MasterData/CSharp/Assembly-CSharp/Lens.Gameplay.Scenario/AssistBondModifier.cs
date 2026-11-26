using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Scenario;

public class AssistBondModifier : ITrainModifier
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
			int num = (int)array[i];
			runtimeData.assistCharData.TryGetValue(num, out var value2);
			if (value2.isBondTrain)
			{
				TDGameEventsCulAssistlevel data = TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance().GetData(num, value2.level);
				if (!(data == null) && data.assistTrainModifier > 0)
				{
					ctx.trainingData.AddBondTrainModify(data.bondTrainModifier);
				}
			}
		}
	}
}
