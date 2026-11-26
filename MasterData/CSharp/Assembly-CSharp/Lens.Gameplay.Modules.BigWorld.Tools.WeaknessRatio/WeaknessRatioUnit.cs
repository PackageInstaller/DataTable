using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.Tools.WeaknessRatio;

[Serializable]
public class WeaknessRatioUnit
{
	public int unitId;

	public List<PreciseCollisionType> collisionTypes = new List<PreciseCollisionType>();

	public List<float> weaknessRatios = new List<float>();

	public void SetWeaknessRatio(PreciseCollisionType preciseCollisionType, float weaknessRatio)
	{
		bool flag = false;
		for (int i = 0; i < collisionTypes.Count; i++)
		{
			if (collisionTypes.get_Item(i) == preciseCollisionType)
			{
				weaknessRatios.set_Item(i, weaknessRatio);
				flag = true;
			}
		}
		if (!flag)
		{
			collisionTypes.Add(preciseCollisionType);
			weaknessRatios.Add(weaknessRatio);
		}
	}

	public bool GetWeaknessRatio(PreciseCollisionType preciseCollisionType, out float weaknessRatio)
	{
		weaknessRatio = 0f;
		for (int i = 0; i < collisionTypes.Count; i++)
		{
			if (collisionTypes.get_Item(i) == preciseCollisionType)
			{
				weaknessRatio = weaknessRatios.get_Item(i);
				return true;
			}
		}
		return false;
	}

	public WeaknessRatioUnit Copy()
	{
		WeaknessRatioUnit weaknessRatioUnit = new WeaknessRatioUnit
		{
			unitId = unitId,
			collisionTypes = new List<PreciseCollisionType>(collisionTypes.Count)
		};
		foreach (PreciseCollisionType collisionType in collisionTypes)
		{
			weaknessRatioUnit.collisionTypes.Add(collisionType);
		}
		weaknessRatioUnit.weaknessRatios = new List<float>(weaknessRatios.Count);
		foreach (float weaknessRatio in weaknessRatios)
		{
			weaknessRatioUnit.weaknessRatios.Add(weaknessRatio);
		}
		return weaknessRatioUnit;
	}
}
