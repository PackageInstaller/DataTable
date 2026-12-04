using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbGameModeConst : BaseTable
{
	private readonly Dictionary<int, GameModeConst> _dataMap;

	private readonly List<GameModeConst> _dataList;

	public Dictionary<int, GameModeConst> DataMap => _dataMap;

	public List<GameModeConst> DataList => _dataList;

	public GameModeConst this[int key] => _dataMap[key];

	public TbGameModeConst(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, GameModeConst>();
		_dataList = new List<GameModeConst>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			GameModeConst gameModeConst = GameModeConst.DeserializeGameModeConst(_buf);
			_dataList.Add(gameModeConst);
			_dataMap.Add(gameModeConst.Id, gameModeConst);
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

	public GameModeConst GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public GameModeConst Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (GameModeConst data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
