using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbInstantFireBehavior : BaseTable
{
	private readonly Dictionary<int, InstantFireBehavior> _dataMap;

	private readonly List<InstantFireBehavior> _dataList;

	public Dictionary<int, InstantFireBehavior> DataMap => _dataMap;

	public List<InstantFireBehavior> DataList => _dataList;

	public InstantFireBehavior this[int key] => _dataMap[key];

	public TbInstantFireBehavior(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, InstantFireBehavior>();
		_dataList = new List<InstantFireBehavior>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			InstantFireBehavior instantFireBehavior = InstantFireBehavior.DeserializeInstantFireBehavior(_buf);
			_dataList.Add(instantFireBehavior);
			_dataMap.Add(instantFireBehavior.Id, instantFireBehavior);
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

	public InstantFireBehavior GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public InstantFireBehavior Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (InstantFireBehavior data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
