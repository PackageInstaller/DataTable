using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class EnemySlotMatrixTemplateAsset : ScriptableObject
{
	public string templateId;

	public string desc;

	public int range;

	public float cellSize = 1f;

	public List<EnemySlotMatrixPointData> points = new List<EnemySlotMatrixPointData>();
}
