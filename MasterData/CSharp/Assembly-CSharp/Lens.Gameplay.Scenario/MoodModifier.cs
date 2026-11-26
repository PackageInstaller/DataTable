using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Scenario;

public class MoodModifier : ITrainModifier
{
	public void Apply(TrainModifierContext ctx)
	{
		int activityID = AzurWorld.scenarioManager.RuntimeData.ActivityID;
		int moodLevel = AzurWorld.scenarioManager.RuntimeData.MoodLevel;
		TDGameEventsCulMood data = TDBaseTable<TDGameEventsCulMoodTable, TDGameEventsCulMood, int>.GetInstance().GetData(activityID, moodLevel);
		int moodModify = (int)((long)((data != null) ? data.moodModifier : 10000) * (long)(ctx.moodBoost + 10000) / 10000);
		ctx.trainingData.SetMoodModify(moodModify);
	}
}
