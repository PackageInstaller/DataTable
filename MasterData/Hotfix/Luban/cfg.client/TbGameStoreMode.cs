using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.client;

public class TbGameStoreMode : BaseTable
{
	private readonly Dictionary<int, GameStoreMode> _dataMap;

	private readonly List<GameStoreMode> _dataList;

	public Dictionary<int, GameStoreMode> DataMap => _dataMap;

	public List<GameStoreMode> DataList => _dataList;

	public GameStoreMode this[int key] => _dataMap[key];

	public TbGameStoreMode(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, GameStoreMode>();
		_dataList = new List<GameStoreMode>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			GameStoreMode gameStoreMode = GameStoreMode.DeserializeGameStoreMode(_buf);
			_dataList.Add(gameStoreMode);
			_dataMap.Add(gameStoreMode.Id, gameStoreMode);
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

	public GameStoreMode GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public GameStoreMode Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (GameStoreMode data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
