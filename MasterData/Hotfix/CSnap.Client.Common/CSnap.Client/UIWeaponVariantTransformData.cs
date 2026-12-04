using System.Collections.Generic;
using CSnap.UIFramework;

namespace CSnap.Client;

public class UIWeaponVariantTransformData : IParameterData
{
	public int weaponSkinId;

	public int id;

	public List<int> variantPlan = new List<int>();

	public int variantTempIndex;

	public bool isInTrial;

	public string addedTimeString;
}
