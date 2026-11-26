using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Tools.WeaknessRatio;

public class WeaknessRatioSO : ScriptableObject
{
	public WeaknessRatioUnit defaultWeaknessRatio = new WeaknessRatioUnit();

	public List<WeaknessRatioUnit> weaknessRatioUnits = new List<WeaknessRatioUnit>();

	public bool HasWeaknessRatioUnit(int unitId)
	{
		return weaknessRatioUnits.FindIndex((WeaknessRatioUnit p) => p.unitId == unitId) != -1;
	}

	public void AddNewWeaknessRatioUnit(int unitId)
	{
		WeaknessRatioUnit weaknessRatioUnit = defaultWeaknessRatio.Copy();
		weaknessRatioUnit.unitId = unitId;
		weaknessRatioUnits.Add(weaknessRatioUnit);
	}

	public void RemoveWeaknessRatioUnit(int unitId)
	{
		for (int num = weaknessRatioUnits.Count - 1; num >= 0; num--)
		{
			if (weaknessRatioUnits.get_Item(num).unitId == unitId)
			{
				weaknessRatioUnits.RemoveAt(num);
			}
		}
	}

	public WeaknessRatioUnit GetWeaknessRatioUnit(int unitId)
	{
		for (int num = weaknessRatioUnits.Count - 1; num >= 0; num--)
		{
			if (weaknessRatioUnits.get_Item(num).unitId == unitId)
			{
				return weaknessRatioUnits.get_Item(num);
			}
		}
		return null;
	}
}
