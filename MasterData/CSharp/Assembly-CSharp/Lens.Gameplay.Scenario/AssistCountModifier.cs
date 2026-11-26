using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Scenario;

public class AssistCountModifier : ITrainModifier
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
			TDGameEventsCulAssistlevel data = TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance().GetData(num, value2.level);
			if (!(data == null))
			{
				if (data.assistTrainModifier > 0)
				{
					ctx.trainingData.AddAssistModify(data.assistTrainModifier);
				}
				if (data.assistTrainAdd.Count > 1)
				{
					ctx.trainingData.AddAddition(data.assistTrainAdd.get_Item(0), data.assistTrainAdd.get_Item(1));
				}
				if (data.assistStaminacost > 0)
				{
					ctx.trainingData.ModifyStamina(data.assistStaminacost - 10000);
				}
				ctx.moodBoost += data.assistmoodModifieradd;
			}
		}
	}
}
