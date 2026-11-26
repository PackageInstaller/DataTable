using System;
using System.Collections.Generic;

namespace Azur.Gameplay.WorldPlayable.HanyouyouChase;

[Serializable]
public class ChasePathEventConfig
{
	public EChasePathEventTriggerType triggerType;

	public string triggerTag;

	public string eventKey;

	public bool oneShot = true;

	public bool onlyWhenChasing = true;

	public List<string> destroyTriggersOnFire;

	public ChasePerformConfig perform;

	public ChaseNpcFlightConfig npcFlight;

	public ChasePlayerFlightConfig playerFlight;

	public ChaseNavOverrideConfig navOverride;
}
