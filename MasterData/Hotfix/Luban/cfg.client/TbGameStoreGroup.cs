using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.client;

public class TbGameStoreGroup : BaseTable
{
	private readonly Dictionary<int, GameStoreGroup> _dataMap;

	private readonly List<GameStoreGroup> _dataList;

	public Dictionary<int, GameStoreGroup> DataMap => _dataMap;

	public List<GameStoreGroup> DataList => _dataList;

	public GameStoreGroup this[int key] => _dataMap[key];

	public TbGameStoreGroup(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, GameStoreGroup>();
		_dataList = new List<GameStoreGroup>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			GameStoreGroup gameStoreGroup = GameStoreGroup.DeserializeGameStoreGroup(_buf);
			_dataList.Add(gameStoreGroup);
			_dataMap.Add(gameStoreGroup.Id, gameStoreGroup);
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

	public GameStoreGroup GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public GameStoreGroup Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (GameStoreGroup data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
