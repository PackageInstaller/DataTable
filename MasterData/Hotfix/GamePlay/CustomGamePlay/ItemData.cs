namespace CustomGamePlay;

public struct ItemData
{
	public uint _itemId;

	public int _num;

	public int _oldNum;

	public ItemData(uint itemId, int num, int oldNum = 0)
	{
		_itemId = itemId;
		_num = num;
		_oldNum = oldNum;
	}

	public ItemData(ItemData itemData)
	{
		_itemId = itemData._itemId;
		_num = itemData._num;
		_oldNum = itemData._oldNum;
	}

	public void Reset()
	{
		_itemId = 0u;
		_num = 0;
		_oldNum = 0;
	}
}
