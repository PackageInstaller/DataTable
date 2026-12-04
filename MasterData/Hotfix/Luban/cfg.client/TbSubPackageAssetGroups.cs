using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.client;

public class TbSubPackageAssetGroups : BaseTable
{
	private readonly Dictionary<int, SubPackageAssetsGroups> _dataMap;

	private readonly List<SubPackageAssetsGroups> _dataList;

	public Dictionary<int, SubPackageAssetsGroups> DataMap => _dataMap;

	public List<SubPackageAssetsGroups> DataList => _dataList;

	public SubPackageAssetsGroups this[int key] => _dataMap[key];

	public TbSubPackageAssetGroups(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, SubPackageAssetsGroups>();
		_dataList = new List<SubPackageAssetsGroups>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			SubPackageAssetsGroups subPackageAssetsGroups = SubPackageAssetsGroups.DeserializeSubPackageAssetsGroups(_buf);
			_dataList.Add(subPackageAssetsGroups);
			_dataMap.Add(subPackageAssetsGroups.Id, subPackageAssetsGroups);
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

	public SubPackageAssetsGroups GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public SubPackageAssetsGroups Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (SubPackageAssetsGroups data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
