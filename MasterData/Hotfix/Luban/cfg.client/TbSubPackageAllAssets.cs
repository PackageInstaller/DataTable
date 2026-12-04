using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.client;

public class TbSubPackageAllAssets : BaseTable
{
	private readonly Dictionary<int, SubPackageAllAssets> _dataMap;

	private readonly List<SubPackageAllAssets> _dataList;

	public Dictionary<int, SubPackageAllAssets> DataMap => _dataMap;

	public List<SubPackageAllAssets> DataList => _dataList;

	public SubPackageAllAssets this[int key] => _dataMap[key];

	public TbSubPackageAllAssets(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, SubPackageAllAssets>();
		_dataList = new List<SubPackageAllAssets>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			SubPackageAllAssets subPackageAllAssets = SubPackageAllAssets.DeserializeSubPackageAllAssets(_buf);
			_dataList.Add(subPackageAllAssets);
			_dataMap.Add(subPackageAllAssets.Id, subPackageAllAssets);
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

	public SubPackageAllAssets GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public SubPackageAllAssets Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (SubPackageAllAssets data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
