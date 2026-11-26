using Azur.Gameplay.Core;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;

namespace Lens.Gameplay.Managers.Trigger;

public class ScenarioActivityIdTrigger : GuideTrigger, IEventCondition
{
	private static readonly int ID = 3043;

	public override int TriggerID => ID;

	public override void RegEvent()
	{
		AzurWorld.scenarioManager?.RegisterEvent(EScenarioEvent.CVActivityIdChanged, OnActivityIdChanged);
		AzurWorld.scenarioManager?.RegisterEvent(EScenarioEvent.CVActivitySelectionChanged, OnActivitySelectionChanged);
	}

	public override void UnRegEvent()
	{
		AzurWorld.scenarioManager?.UnregisterEvent(EScenarioEvent.CVActivityIdChanged, OnActivityIdChanged);
		AzurWorld.scenarioManager?.UnregisterEvent(EScenarioEvent.CVActivitySelectionChanged, OnActivitySelectionChanged);
	}

	private void OnActivityIdChanged(EScenarioEvent id, VarList args)
	{
		if (IsInScenarioWorld())
		{
			TryTriggerGuideByParams(0);
		}
	}

	private void OnActivitySelectionChanged(EScenarioEvent id, VarList args)
	{
		if (!IsInScenarioWorld())
		{
			TryTriggerGuideByParams(0);
		}
	}

	private static bool IsInScenarioWorld()
	{
		int curWorldId = AzurWorld.Instance.CurWorldId;
		if (curWorldId != 28)
		{
			return curWorldId == 29;
		}
		return true;
	}

	public override bool Check(object eventDara, string cfgData)
	{
		if (!TryParseInt(cfgData, out var v))
		{
			return false;
		}
		ScenarioManager scenarioManager = AzurWorld.scenarioManager;
		return (IsInScenarioWorld() ? scenarioManager.RuntimeData.ActivityID : scenarioManager.GlobalData.CurSelectionID) == v;
	}
}
