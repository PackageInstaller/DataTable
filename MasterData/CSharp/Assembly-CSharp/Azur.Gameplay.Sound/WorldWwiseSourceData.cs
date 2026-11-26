using System;
using AK.Wwise;

namespace Azur.Gameplay.Sound;

[Serializable]
public struct WorldWwiseSourceData
{
	public string eventName;

	public string auxBusName;

	public string groupName;

	public string stateName;

	public WwiseTriggerType wwiseTriggerType;
}
