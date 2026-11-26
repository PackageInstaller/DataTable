using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;

namespace Lens.Gameplay.Managers.Trigger;

public class ScenarioEndBookEnabledTrigger : GuideTrigger, IEventCondition
{
	private static readonly int ID = 3031;

	public override int TriggerID => ID;

	public override void RegEvent()
	{
	}

	public override void UnRegEvent()
	{
	}

	public override bool Check(object eventDara, string cfgData)
	{
		if (!TryParseInt(cfgData, out var v))
		{
			return false;
		}
		int curSelectionID = AzurWorld.scenarioManager.GlobalData.CurSelectionID;
		if (v == 0)
		{
			return AzurWorld.scenarioManager.GlobalData.GetEndBookCptNum(curSelectionID) > 0;
		}
		EndBookSave endBookData = AzurWorld.scenarioManager.GlobalData.GetEndBookData(curSelectionID, v);
		if (endBookData != null)
		{
			return !endBookData.GetIsLock();
		}
		return false;
	}
}
