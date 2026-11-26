using System.Collections.Generic;
using Azur.Gameplay.Core;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;

namespace Lens.Gameplay.Managers.Trigger;

public class ScenarioCVStaminaChangedTrigger : GuideTrigger, IEventCondition
{
	private static readonly int ID = 3030;

	public override int TriggerID => ID;

	public override void RegEvent()
	{
		AzurWorld.scenarioManager?.RegisterEvent(EScenarioEvent.CVStaminaChanged, OnCVStaminaChanged);
	}

	public override void UnRegEvent()
	{
		AzurWorld.scenarioManager?.UnregisterEvent(EScenarioEvent.CVStaminaChanged, OnCVStaminaChanged);
	}

	private void OnCVStaminaChanged(EScenarioEvent id, VarList args)
	{
		TryTriggerGuideByParams(0);
	}

	public override bool Check(object eventDara, string cfgData)
	{
		List<int> list = TryParseListInt(cfgData);
		if (list.Count < 2)
		{
			return false;
		}
		int stamina = AzurWorld.scenarioManager.RuntimeData.Stamina;
		int num = list.get_Item(0);
		int num2 = list.get_Item(1);
		return num switch
		{
			1 => stamina == num2, 
			2 => stamina > num2, 
			3 => stamina < num2, 
			4 => stamina >= num2, 
			5 => stamina <= num2, 
			_ => false, 
		};
	}
}
