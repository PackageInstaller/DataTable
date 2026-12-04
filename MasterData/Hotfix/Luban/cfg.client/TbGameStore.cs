using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.client;

public class TbGameStore : BaseTable
{
	private readonly Dictionary<int, GameStore> _dataMap;

	private readonly List<GameStore> _dataList;

	public Dictionary<int, GameStore> DataMap => _dataMap;

	public List<GameStore> DataList => _dataList;

	public GameStore this[int key] => _dataMap[key];

	public TbGameStore(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, GameStore>();
		_dataList = new List<GameStore>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			GameStore gameStore = GameStore.DeserializeGameStore(_buf);
			_dataList.Add(gameStore);
			_dataMap.Add(gameStore.Id, gameStore);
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

	public GameStore GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public GameStore Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (GameStore data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
