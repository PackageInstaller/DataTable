using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbRoleType : BaseTable
{
	private readonly Dictionary<int, RoleType> _dataMap;

	private readonly List<RoleType> _dataList;

	public Dictionary<int, RoleType> DataMap => _dataMap;

	public List<RoleType> DataList => _dataList;

	public RoleType this[int key] => _dataMap[key];

	public TbRoleType(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, RoleType>();
		_dataList = new List<RoleType>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			RoleType roleType = RoleType.DeserializeRoleType(_buf);
			_dataList.Add(roleType);
			_dataMap.Add(roleType.Id, roleType);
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

	public RoleType GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public RoleType Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (RoleType data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
