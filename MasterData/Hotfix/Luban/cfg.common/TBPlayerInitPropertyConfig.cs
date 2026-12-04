using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TBPlayerInitPropertyConfig : BaseTable
{
	private readonly Dictionary<int, PlayerInitPropertyConfig> _dataMap;

	private readonly List<PlayerInitPropertyConfig> _dataList;

	public Dictionary<int, PlayerInitPropertyConfig> DataMap => _dataMap;

	public List<PlayerInitPropertyConfig> DataList => _dataList;

	public PlayerInitPropertyConfig this[int key] => _dataMap[key];

	public TBPlayerInitPropertyConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, PlayerInitPropertyConfig>();
		_dataList = new List<PlayerInitPropertyConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			PlayerInitPropertyConfig playerInitPropertyConfig = PlayerInitPropertyConfig.DeserializePlayerInitPropertyConfig(_buf);
			_dataList.Add(playerInitPropertyConfig);
			_dataMap.Add(playerInitPropertyConfig.Id, playerInitPropertyConfig);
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

	public PlayerInitPropertyConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public PlayerInitPropertyConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (PlayerInitPropertyConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
