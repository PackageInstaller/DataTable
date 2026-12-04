using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbGameRating : BaseTable
{
	private readonly Dictionary<int, GameRating> _dataMap;

	private readonly List<GameRating> _dataList;

	public Dictionary<int, GameRating> DataMap => _dataMap;

	public List<GameRating> DataList => _dataList;

	public GameRating this[int key] => _dataMap[key];

	public TbGameRating(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, GameRating>();
		_dataList = new List<GameRating>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			GameRating gameRating = GameRating.DeserializeGameRating(_buf);
			_dataList.Add(gameRating);
			_dataMap.Add(gameRating.Id, gameRating);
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

	public GameRating GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public GameRating Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (GameRating data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
