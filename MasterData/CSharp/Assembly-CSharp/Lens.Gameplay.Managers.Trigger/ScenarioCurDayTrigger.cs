using Azur.Gameplay.Core;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;

namespace Lens.Gameplay.Managers.Trigger;

public class ScenarioCurDayTrigger : GuideTrigger, IEventCondition
{
	private static readonly int ID = 3040;

	public override int TriggerID => ID;

	public override void RegEvent()
	{
		AzurWorld.scenarioManager?.RegisterEvent(EScenarioEvent.CVStateChanged, OnCVStateChanged);
	}

	public override void UnRegEvent()
	{
		AzurWorld.scenarioManager?.UnregisterEvent(EScenarioEvent.CVStateChanged, OnCVStateChanged);
	}

	private void OnCVStateChanged(EScenarioEvent id, VarList args)
	{
		TryTriggerGuideByParams(0);
	}

	public override bool Check(object eventDara, string cfgData)
	{
		if (!TryParseInt(cfgData, out var v))
		{
			return false;
		}
		return AzurWorld.scenarioManager.RuntimeData.CurTrainStage == v;
	}
}
