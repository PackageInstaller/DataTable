using CSnap.UIFramework;

namespace CSnap.Client;

public class ItemBoxSkinPackOptional : IParameterData
{
	public ItemInfo ItemInfo;

	public ItemBoxSkinCheckEnum Type;

	public ItemBoxSkinPackOptional(ItemInfo itemInfo, ItemBoxSkinCheckEnum type)
	{
		ItemInfo = itemInfo;
		Type = type;
	}
}
