using System.Collections.Generic;
using Lens.Gameplay.UI.Util;

namespace Lens.Gameplay.UI.Home;

public class ProductConfigData
{
	public int Id;

	public int Quality;

	public int ProductId;

	public List<int> ProductIdList;

	public bool IsFood;

	public int FoodGroupId;

	public bool IsLock;

	public bool IsGray;

	public bool OverLimit;

	public bool LockIconActive;

	public string UnlockText;

	public bool PetNeededIconActive;

	public RewardData ItemData;

	public string ItemName;

	public int BuildingId;

	public int TabId;

	public int FoodType;

	public int DefaultCommonItemId;

	public string CommonIcon;

	public int PriceChangePercent;
}
