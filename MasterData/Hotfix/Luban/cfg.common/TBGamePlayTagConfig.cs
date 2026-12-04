using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TBGamePlayTagConfig : BaseTable
{
	private readonly Dictionary<int, GamePlayTagConfig> _dataMap;

	private readonly List<GamePlayTagConfig> _dataList;

	public Dictionary<int, GamePlayTagConfig> DataMap => _dataMap;

	public List<GamePlayTagConfig> DataList => _dataList;

	public GamePlayTagConfig this[int key] => _dataMap[key];

	public TBGamePlayTagConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, GamePlayTagConfig>();
		_dataList = new List<GamePlayTagConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			GamePlayTagConfig gamePlayTagConfig = GamePlayTagConfig.DeserializeGamePlayTagConfig(_buf);
			_dataList.Add(gamePlayTagConfig);
			_dataMap.Add(gamePlayTagConfig.Id, gamePlayTagConfig);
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

	public GamePlayTagConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public GamePlayTagConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (GamePlayTagConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
