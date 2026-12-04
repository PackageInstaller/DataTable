using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbGameRewardConfig : BaseTable
{
	private readonly Dictionary<int, GameRewardConfig> _dataMap;

	private readonly List<GameRewardConfig> _dataList;

	public Dictionary<int, GameRewardConfig> DataMap => _dataMap;

	public List<GameRewardConfig> DataList => _dataList;

	public GameRewardConfig this[int key] => _dataMap[key];

	public TbGameRewardConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, GameRewardConfig>();
		_dataList = new List<GameRewardConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			GameRewardConfig gameRewardConfig = GameRewardConfig.DeserializeGameRewardConfig(_buf);
			_dataList.Add(gameRewardConfig);
			_dataMap.Add(gameRewardConfig.Id, gameRewardConfig);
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

	public GameRewardConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public GameRewardConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (GameRewardConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
