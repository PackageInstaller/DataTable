using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbInstantFireBehaviorGroup : BaseTable
{
	private readonly Dictionary<int, InstantFireBehaviorGroup> _dataMap;

	private readonly List<InstantFireBehaviorGroup> _dataList;

	public Dictionary<int, InstantFireBehaviorGroup> DataMap => _dataMap;

	public List<InstantFireBehaviorGroup> DataList => _dataList;

	public InstantFireBehaviorGroup this[int key] => _dataMap[key];

	public TbInstantFireBehaviorGroup(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, InstantFireBehaviorGroup>();
		_dataList = new List<InstantFireBehaviorGroup>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			InstantFireBehaviorGroup instantFireBehaviorGroup = InstantFireBehaviorGroup.DeserializeInstantFireBehaviorGroup(_buf);
			_dataList.Add(instantFireBehaviorGroup);
			_dataMap.Add(instantFireBehaviorGroup.Id, instantFireBehaviorGroup);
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

	public InstantFireBehaviorGroup GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public InstantFireBehaviorGroup Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (InstantFireBehaviorGroup data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
