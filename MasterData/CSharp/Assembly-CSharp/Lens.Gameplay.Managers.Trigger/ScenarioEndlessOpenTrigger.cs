using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Managers.Trigger;

public class ScenarioEndlessOpenTrigger : GuideTrigger, IEventCondition
{
	private static readonly int ID = 3032;

	public override int TriggerID => ID;

	public override void RegEvent()
	{
	}

	public override void UnRegEvent()
	{
	}

	public override bool Check(object eventDara, string cfgData)
	{
		return AzurWorld.scenarioManager.EndlessTrial.Data.GetEndlessIsOpen(AzurWorld.scenarioManager.GlobalData.CurSelectionID);
	}
}
