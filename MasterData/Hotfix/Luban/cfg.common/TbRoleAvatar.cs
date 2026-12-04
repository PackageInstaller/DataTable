using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbRoleAvatar : BaseTable
{
	private readonly Dictionary<int, RoleAvatarConfig> _dataMap;

	private readonly List<RoleAvatarConfig> _dataList;

	public Dictionary<int, RoleAvatarConfig> DataMap => _dataMap;

	public List<RoleAvatarConfig> DataList => _dataList;

	public RoleAvatarConfig this[int key] => _dataMap[key];

	public TbRoleAvatar(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, RoleAvatarConfig>();
		_dataList = new List<RoleAvatarConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			RoleAvatarConfig roleAvatarConfig = RoleAvatarConfig.DeserializeRoleAvatarConfig(_buf);
			_dataList.Add(roleAvatarConfig);
			_dataMap.Add(roleAvatarConfig.Id, roleAvatarConfig);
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

	public RoleAvatarConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public RoleAvatarConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (RoleAvatarConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
