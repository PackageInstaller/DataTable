using System.Collections.Generic;
using cfg.common;

namespace CSnap.Client;

public class WeaponVariantData
{
	public int variantIdx;

	public int weaponId;

	public int variantType;

	public WeaponSkinVariant tbVariant;

	public bool bUnlock;

	public bool showTrial;

	public List<int> variantPlan = new List<int>();

	public int variantId
	{
		get
		{
			if (tbVariant != null)
			{
				return tbVariant.Id;
			}
			return 0;
		}
	}
}
