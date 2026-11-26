using UnityEngine;

namespace Lens.RenderPipeline.PrefabBrush;

[CreateAssetMenu(menuName = "CreateCustomAsset/Prefab Brush Presets")]
public class PrefabBrushPresets : ScriptableObject
{
	public Unit[] units;

	public Unit GetUnit(GameObject prefab)
	{
		Unit[] array = units;
		foreach (Unit unit in array)
		{
			if (unit.prefab == prefab)
			{
				return unit;
			}
		}
		return null;
	}
}
