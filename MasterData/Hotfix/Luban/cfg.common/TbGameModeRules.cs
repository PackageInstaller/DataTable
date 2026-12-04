using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbGameModeRules : BaseTable
{
	private readonly Dictionary<int, GameModeRules> _dataMap;

	private readonly List<GameModeRules> _dataList;

	public Dictionary<int, GameModeRules> DataMap => _dataMap;

	public List<GameModeRules> DataList => _dataList;

	public GameModeRules this[int key] => _dataMap[key];

	public TbGameModeRules(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, GameModeRules>();
		_dataList = new List<GameModeRules>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			GameModeRules gameModeRules = GameModeRules.DeserializeGameModeRules(_buf);
			_dataList.Add(gameModeRules);
			_dataMap.Add(gameModeRules.Id, gameModeRules);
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

	public GameModeRules GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public GameModeRules Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (GameModeRules data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
