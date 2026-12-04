using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbShopList : BaseTable
{
	private readonly Dictionary<int, ShopList> _dataMap;

	private readonly List<ShopList> _dataList;

	public Dictionary<int, ShopList> DataMap => _dataMap;

	public List<ShopList> DataList => _dataList;

	public ShopList this[int key] => _dataMap[key];

	public TbShopList(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, ShopList>();
		_dataList = new List<ShopList>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			ShopList shopList = ShopList.DeserializeShopList(_buf);
			_dataList.Add(shopList);
			_dataMap.Add(shopList.Id, shopList);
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

	public ShopList GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public ShopList Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (ShopList data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
