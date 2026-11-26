using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public abstract class GameplayElementsData : ScriptableObject
{
	public List<GameplayElementTransformData> posList = new List<GameplayElementTransformData>();
}
