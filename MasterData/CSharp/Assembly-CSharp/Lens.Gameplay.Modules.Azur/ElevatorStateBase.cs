using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public abstract class ElevatorStateBase
{
	public List<GameObjectActivePair> activeControlList = new List<GameObjectActivePair>();

	public abstract string GetStateName();
}
