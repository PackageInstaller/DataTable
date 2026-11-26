using Azur.Gameplay.Core;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;

namespace Lens.Gameplay.Managers.Trigger;

public class ScenarioStartingTrigger : GuideTrigger, IEventCondition
{
	private static readonly int ID = 3041;

	public override int TriggerID => ID;

	public override void RegEvent()
	{
		AzurWorld.scenarioManager?.RegisterEvent(EScenarioEvent.CVDataChange, OnCVDataChange);
	}

	public override void UnRegEvent()
	{
		AzurWorld.scenarioManager?.UnregisterEvent(EScenarioEvent.CVDataChange, OnCVDataChange);
	}

	private void OnCVDataChange(EScenarioEvent id, VarList args)
	{
		TryTriggerGuideByParams(0);
	}

	public override bool Check(object eventDara, string cfgData)
	{
		if (!TryParseInt(cfgData, out var v))
		{
			return false;
		}
		return AzurWorld.scenarioManager.RuntimeData.StartId == v;
	}
}
