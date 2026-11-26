using System.Collections.Generic;

namespace Lens.Gameplay.Managers.Trigger;

public class GuideTriggerManager
{
	private readonly Dictionary<int, IGuideTrigger> _triggers = new Dictionary<int, IGuideTrigger>();

	public ICollection<int> TriggerIds => _triggers.Keys;

	public void Init()
	{
		if (_triggers.Count <= 0)
		{
			RegisterTrigger(new ScenarioCVSStateChangedTrigger());
			RegisterTrigger(new ScenarioCVStaminaChangedTrigger());
			RegisterTrigger(new ScenarioCVTrainReadyPreChooseTrigger());
			RegisterTrigger(new MultiDungeonTrigger());
			RegisterTrigger(new ScenarioEndlessOpenTrigger());
			RegisterTrigger(new ScenarioEndBookEnabledTrigger());
			RegisterTrigger(new ScenarioCurDayTrigger());
			RegisterTrigger(new ScenarioStartingTrigger());
			RegisterTrigger(new ScenarioActivityIdTrigger());
		}
	}

	public void Dispose()
	{
		foreach (IGuideTrigger value in _triggers.Values)
		{
			value.UnRegEvent();
		}
		_triggers.Clear();
	}

	private void RegisterTrigger(IGuideTrigger trigger)
	{
		_triggers.Add(trigger.TriggerID, trigger);
		trigger.RegEvent();
	}

	public bool TryGetTrigger(int triggerId, out IGuideTrigger trigger)
	{
		return _triggers.TryGetValue(triggerId, out trigger);
	}
}
