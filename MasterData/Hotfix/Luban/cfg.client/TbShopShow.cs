using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.client;

public class TbShopShow : BaseTable
{
	private readonly Dictionary<int, ShopShow> _dataMap;

	private readonly List<ShopShow> _dataList;

	public Dictionary<int, ShopShow> DataMap => _dataMap;

	public List<ShopShow> DataList => _dataList;

	public ShopShow this[int key] => _dataMap[key];

	public TbShopShow(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, ShopShow>();
		_dataList = new List<ShopShow>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			ShopShow shopShow = ShopShow.DeserializeShopShow(_buf);
			_dataList.Add(shopShow);
			_dataMap.Add(shopShow.Id, shopShow);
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

	public ShopShow GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public ShopShow Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (ShopShow data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
