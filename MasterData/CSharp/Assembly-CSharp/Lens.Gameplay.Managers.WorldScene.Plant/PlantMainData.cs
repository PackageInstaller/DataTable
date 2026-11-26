using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Plant;

public class PlantMainData : ScriptableObject
{
	public List<Vector2Int> cellPoses;

	public int groupCount;

	public int cellSize;

	public int cullingSize;

	public bool hasCutGrass;
}
