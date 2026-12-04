using cfg.common;

namespace CSnap.Client;

public class ItemInfo
{
	public ulong guid;

	public uint id;

	public long count;

	public bool isNew;

	public bool isLock;

	public ItemsBase itemBase;

	public long expireTime;

	public ItemInfo()
	{
	}

	public ItemInfo(ulong guid, uint id, long count, bool isNew, bool isLock, ItemsBase itemBase, long expireTime)
	{
		this.guid = guid;
		this.id = id;
		this.count = count;
		this.isNew = isNew;
		this.isLock = isLock;
		this.itemBase = itemBase;
		this.expireTime = expireTime;
	}

	public ItemInfo(uint id)
	{
		this.id = id;
		itemBase = PbConfigManager.GetTables().TbItemsBase.Get((int)id);
	}

	public static bool CheckIsNew(ItemInfo itemInfo)
	{
		if (!itemInfo.isNew)
		{
			return false;
		}
		if (itemInfo.itemBase.Type < 100 || (itemInfo.itemBase.Bag & 1) != 1)
		{
			return false;
		}
		return itemInfo.isNew;
	}
}
