using System.Collections.Generic;
using Luban.Serialization;
using cfg.common;

namespace cfg.client;

public class TbRolePrefabConfig : BaseTable
{
	private readonly Dictionary<RoleName, RolePrefabConfig> _dataMap;

	private readonly List<RolePrefabConfig> _dataList;

	public Dictionary<RoleName, RolePrefabConfig> DataMap => _dataMap;

	public List<RolePrefabConfig> DataList => _dataList;

	public RolePrefabConfig this[RoleName key] => _dataMap[key];

	public TbRolePrefabConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<RoleName, RolePrefabConfig>();
		_dataList = new List<RolePrefabConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			RolePrefabConfig rolePrefabConfig = RolePrefabConfig.DeserializeRolePrefabConfig(_buf);
			_dataList.Add(rolePrefabConfig);
			_dataMap.Add(rolePrefabConfig.NameEnum, rolePrefabConfig);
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

	public RolePrefabConfig GetOrDefault(RoleName key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public RolePrefabConfig Get(RoleName key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (RolePrefabConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
