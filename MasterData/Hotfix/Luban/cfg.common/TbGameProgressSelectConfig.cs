using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbGameProgressSelectConfig : BaseTable
{
	private readonly Dictionary<int, GameProgressSelectConfig> _dataMap;

	private readonly List<GameProgressSelectConfig> _dataList;

	public Dictionary<int, GameProgressSelectConfig> DataMap => _dataMap;

	public List<GameProgressSelectConfig> DataList => _dataList;

	public GameProgressSelectConfig this[int key] => _dataMap[key];

	public TbGameProgressSelectConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, GameProgressSelectConfig>();
		_dataList = new List<GameProgressSelectConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			GameProgressSelectConfig gameProgressSelectConfig = GameProgressSelectConfig.DeserializeGameProgressSelectConfig(_buf);
			_dataList.Add(gameProgressSelectConfig);
			_dataMap.Add(gameProgressSelectConfig.Id, gameProgressSelectConfig);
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

	public GameProgressSelectConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public GameProgressSelectConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (GameProgressSelectConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
