using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbGameConst : BaseTable
{
	private readonly Dictionary<int, GameConst> _dataMap;

	private readonly List<GameConst> _dataList;

	public Dictionary<int, GameConst> DataMap => _dataMap;

	public List<GameConst> DataList => _dataList;

	public GameConst this[int key] => _dataMap[key];

	public TbGameConst(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, GameConst>();
		_dataList = new List<GameConst>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			GameConst gameConst = GameConst.DeserializeGameConst(_buf);
			_dataList.Add(gameConst);
			_dataMap.Add(gameConst.Id, gameConst);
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

	public GameConst GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public GameConst Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (GameConst data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
