using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbRoleSkinsPerformance : BaseTable
{
	private readonly Dictionary<int, RoleSkinsPerformance> _dataMap;

	private readonly List<RoleSkinsPerformance> _dataList;

	public Dictionary<int, RoleSkinsPerformance> DataMap => _dataMap;

	public List<RoleSkinsPerformance> DataList => _dataList;

	public RoleSkinsPerformance this[int key] => _dataMap[key];

	public TbRoleSkinsPerformance(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, RoleSkinsPerformance>();
		_dataList = new List<RoleSkinsPerformance>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			RoleSkinsPerformance roleSkinsPerformance = RoleSkinsPerformance.DeserializeRoleSkinsPerformance(_buf);
			_dataList.Add(roleSkinsPerformance);
			_dataMap.Add(roleSkinsPerformance.Id, roleSkinsPerformance);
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

	public RoleSkinsPerformance GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public RoleSkinsPerformance Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (RoleSkinsPerformance data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
