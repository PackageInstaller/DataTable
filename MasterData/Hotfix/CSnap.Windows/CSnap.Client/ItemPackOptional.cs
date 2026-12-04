using CSnap.UIFramework;

namespace CSnap.Client;

public class ItemPackOptional : IParameterData
{
	public ItemInfo ItemInfo;

	public ItemBoxSkinCheckEnum Type;

	public ItemPackOptional(ItemInfo itemInfo)
	{
		ItemInfo = itemInfo;
	}

	public ItemPackOptional(ItemInfo itemInfo, ItemBoxSkinCheckEnum type)
	{
		ItemInfo = itemInfo;
		Type = type;
	}
}
