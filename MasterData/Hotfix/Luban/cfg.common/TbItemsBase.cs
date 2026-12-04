using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbItemsBase : BaseTable
{
	private readonly Dictionary<int, ItemsBase> _dataMap;

	private readonly List<ItemsBase> _dataList;

	public Dictionary<int, ItemsBase> DataMap => _dataMap;

	public List<ItemsBase> DataList => _dataList;

	public ItemsBase this[int key] => _dataMap[key];

	public TbItemsBase(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, ItemsBase>();
		_dataList = new List<ItemsBase>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			ItemsBase itemsBase = ItemsBase.DeserializeItemsBase(_buf);
			_dataList.Add(itemsBase);
			_dataMap.Add(itemsBase.Id, itemsBase);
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

	public ItemsBase GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public ItemsBase Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (ItemsBase data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
