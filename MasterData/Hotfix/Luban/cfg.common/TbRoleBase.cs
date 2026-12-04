using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbRoleBase : BaseTable
{
	private readonly Dictionary<int, RoleBaseConfig> _dataMap;

	private readonly List<RoleBaseConfig> _dataList;

	public Dictionary<int, RoleBaseConfig> DataMap => _dataMap;

	public List<RoleBaseConfig> DataList => _dataList;

	public RoleBaseConfig this[int key] => _dataMap[key];

	public TbRoleBase(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, RoleBaseConfig>();
		_dataList = new List<RoleBaseConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			RoleBaseConfig roleBaseConfig = RoleBaseConfig.DeserializeRoleBaseConfig(_buf);
			_dataList.Add(roleBaseConfig);
			_dataMap.Add(roleBaseConfig.Id, roleBaseConfig);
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

	public RoleBaseConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public RoleBaseConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (RoleBaseConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
