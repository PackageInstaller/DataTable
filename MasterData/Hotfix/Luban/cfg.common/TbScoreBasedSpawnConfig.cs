using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbScoreBasedSpawnConfig : BaseTable
{
	private readonly Dictionary<int, ScoreBasedSpawnConfig> _dataMap;

	private readonly List<ScoreBasedSpawnConfig> _dataList;

	public Dictionary<int, ScoreBasedSpawnConfig> DataMap => _dataMap;

	public List<ScoreBasedSpawnConfig> DataList => _dataList;

	public ScoreBasedSpawnConfig this[int key] => _dataMap[key];

	public TbScoreBasedSpawnConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, ScoreBasedSpawnConfig>();
		_dataList = new List<ScoreBasedSpawnConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			ScoreBasedSpawnConfig scoreBasedSpawnConfig = ScoreBasedSpawnConfig.DeserializeScoreBasedSpawnConfig(_buf);
			_dataList.Add(scoreBasedSpawnConfig);
			_dataMap.Add(scoreBasedSpawnConfig.Id, scoreBasedSpawnConfig);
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

	public ScoreBasedSpawnConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public ScoreBasedSpawnConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (ScoreBasedSpawnConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
