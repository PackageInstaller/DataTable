using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbPlayerRoleCreateConfig : BaseTable
{
	private readonly Dictionary<int, PlayerRoleCreateConfig> _dataMap;

	private readonly List<PlayerRoleCreateConfig> _dataList;

	public Dictionary<int, PlayerRoleCreateConfig> DataMap => _dataMap;

	public List<PlayerRoleCreateConfig> DataList => _dataList;

	public PlayerRoleCreateConfig this[int key] => _dataMap[key];

	public TbPlayerRoleCreateConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, PlayerRoleCreateConfig>();
		_dataList = new List<PlayerRoleCreateConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			PlayerRoleCreateConfig playerRoleCreateConfig = PlayerRoleCreateConfig.DeserializePlayerRoleCreateConfig(_buf);
			_dataList.Add(playerRoleCreateConfig);
			_dataMap.Add(playerRoleCreateConfig.Id, playerRoleCreateConfig);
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

	public PlayerRoleCreateConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public PlayerRoleCreateConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (PlayerRoleCreateConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
