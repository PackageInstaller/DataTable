namespace Lens.Gameplay.UI;

public class AccessoryEquipmentFilterItem : ModuleAccessorySmeltingSortFilter.IItemInputData
{
	public int guid;

	public int itemId;

	public int GetItemId()
	{
		return itemId;
	}

	public int GetItemType()
	{
		return 15;
	}

	public long GetGuid()
	{
		return guid;
	}
}
