using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbProductList : BaseTable
{
	private readonly Dictionary<int, ProductList> _dataMap;

	private readonly List<ProductList> _dataList;

	public Dictionary<int, ProductList> DataMap => _dataMap;

	public List<ProductList> DataList => _dataList;

	public ProductList this[int key] => _dataMap[key];

	public TbProductList(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, ProductList>();
		_dataList = new List<ProductList>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			ProductList productList = ProductList.DeserializeProductList(_buf);
			_dataList.Add(productList);
			_dataMap.Add(productList.Id, productList);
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

	public ProductList GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public ProductList Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (ProductList data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
