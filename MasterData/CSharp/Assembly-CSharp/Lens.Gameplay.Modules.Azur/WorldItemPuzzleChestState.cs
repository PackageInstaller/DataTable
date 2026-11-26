using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public class WorldItemPuzzleChestState
{
	public string stateName;

	public List<GameObjectActivePair> activeList = new List<GameObjectActivePair>();
}
