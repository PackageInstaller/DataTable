using System;

namespace Azur.Gameplay.Timeline;

[Serializable]
public class StateTransition
{
	public string fromStateGuid;

	public string toStateGuid;

	public string name;
}
