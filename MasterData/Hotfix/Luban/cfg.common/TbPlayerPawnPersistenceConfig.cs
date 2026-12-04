using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbPlayerPawnPersistenceConfig : BaseTable
{
	private readonly Dictionary<int, PlayerPawnPersistenceConfig> _dataMap;

	private readonly List<PlayerPawnPersistenceConfig> _dataList;

	public Dictionary<int, PlayerPawnPersistenceConfig> DataMap => _dataMap;

	public List<PlayerPawnPersistenceConfig> DataList => _dataList;

	public PlayerPawnPersistenceConfig this[int key] => _dataMap[key];

	public TbPlayerPawnPersistenceConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, PlayerPawnPersistenceConfig>();
		_dataList = new List<PlayerPawnPersistenceConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			PlayerPawnPersistenceConfig playerPawnPersistenceConfig = PlayerPawnPersistenceConfig.DeserializePlayerPawnPersistenceConfig(_buf);
			_dataList.Add(playerPawnPersistenceConfig);
			_dataMap.Add(playerPawnPersistenceConfig.Id, playerPawnPersistenceConfig);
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

	public PlayerPawnPersistenceConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public PlayerPawnPersistenceConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (PlayerPawnPersistenceConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
