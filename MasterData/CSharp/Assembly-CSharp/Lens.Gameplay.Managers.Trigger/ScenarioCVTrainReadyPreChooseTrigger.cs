using System;
using Azur.Gameplay.Core;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;

namespace Lens.Gameplay.Managers.Trigger;

public class ScenarioCVTrainReadyPreChooseTrigger : GuideTrigger, IEventCondition
{
	private static readonly int ID = 3033;

	public override int TriggerID => ID;

	public override void RegEvent()
	{
		AzurWorld.scenarioManager?.RegisterEvent(EScenarioEvent.CVTrainReadyPreChoose, OnCVTrainReadyPreChoose);
	}

	public override void UnRegEvent()
	{
		AzurWorld.scenarioManager?.UnregisterEvent(EScenarioEvent.CVTrainReadyPreChoose, OnCVTrainReadyPreChoose);
	}

	private void OnCVTrainReadyPreChoose(EScenarioEvent id, VarList args)
	{
		int num = ((args.GetObject(0) is TrainingData trainingData && trainingData.IsBondTrain()) ? 1 : 0);
		TryTriggerGuideByParams(num);
	}

	public override bool Check(object eventDara, string cfgData)
	{
		if (eventDara != null)
		{
			return Convert.ToInt32(eventDara) == 1;
		}
		return false;
	}
}
