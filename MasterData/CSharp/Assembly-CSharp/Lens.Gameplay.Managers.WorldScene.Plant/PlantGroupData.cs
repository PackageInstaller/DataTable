using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Plant;

public class PlantGroupData : ScriptableObject
{
	public LODUnit[] lodUnits;

	public LODUnit[] cutLodUnits;

	public float lodSize;

	public bool castShadow;

	public bool HasCutModel
	{
		get
		{
			if (cutLodUnits != null)
			{
				return cutLodUnits.Length != 0;
			}
			return false;
		}
	}

	public bool HasLod
	{
		get
		{
			if (lodUnits != null)
			{
				return lodUnits.Length > 1;
			}
			return false;
		}
	}
}
