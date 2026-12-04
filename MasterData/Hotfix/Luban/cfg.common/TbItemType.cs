using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbItemType : BaseTable
{
	private readonly Dictionary<int, ItemType> _dataMap;

	private readonly List<ItemType> _dataList;

	public Dictionary<int, ItemType> DataMap => _dataMap;

	public List<ItemType> DataList => _dataList;

	public ItemType this[int key] => _dataMap[key];

	public TbItemType(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, ItemType>();
		_dataList = new List<ItemType>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			ItemType itemType = ItemType.DeserializeItemType(_buf);
			_dataList.Add(itemType);
			_dataMap.Add(itemType.Id, itemType);
		}
	}

	public void Release()
	{
		if (_dataMap != null)
		{
			_dataMap.Clear();
		}
		if (_dataList != null)
		{
			_dataList.Clear();
		}
	}

	public ItemType GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public ItemType Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (ItemType data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
