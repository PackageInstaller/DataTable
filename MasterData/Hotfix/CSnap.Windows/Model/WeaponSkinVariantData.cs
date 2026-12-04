using System.Collections.Generic;

namespace Model;

public class WeaponSkinVariantData : TrialCardItem
{
	public int variantId;

	public int variantType;

	public int weaponId;

	public int itemId;

	public ulong guid;

	public List<int> variantPlan = new List<int>();

	public bool isShow;
}
