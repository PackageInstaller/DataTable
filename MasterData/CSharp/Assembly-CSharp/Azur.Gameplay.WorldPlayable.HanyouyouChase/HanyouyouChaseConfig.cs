using System;
using System.Collections.Generic;

namespace Azur.Gameplay.WorldPlayable.HanyouyouChase;

[Serializable]
public class HanyouyouChaseConfig
{
	public string npcTag;

	public string endTriggerTag;

	public bool pauseBevTreeOnCreated = true;

	public float fleeDelay;

	public string hintText;

	public float hintTime;

	public List<ChasePathEventConfig> pathEvents;

	public string stopBGMEventName;
}
