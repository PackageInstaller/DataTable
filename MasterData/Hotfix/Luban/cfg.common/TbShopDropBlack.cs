using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbShopDropBlack : BaseTable
{
	private readonly Dictionary<int, ShopDropBlack> _dataMap;

	private readonly List<ShopDropBlack> _dataList;

	public Dictionary<int, ShopDropBlack> DataMap => _dataMap;

	public List<ShopDropBlack> DataList => _dataList;

	public ShopDropBlack this[int key] => _dataMap[key];

	public TbShopDropBlack(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, ShopDropBlack>();
		_dataList = new List<ShopDropBlack>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			ShopDropBlack shopDropBlack = ShopDropBlack.DeserializeShopDropBlack(_buf);
			_dataList.Add(shopDropBlack);
			_dataMap.Add(shopDropBlack.Id, shopDropBlack);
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

	public ShopDropBlack GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public ShopDropBlack Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (ShopDropBlack data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
