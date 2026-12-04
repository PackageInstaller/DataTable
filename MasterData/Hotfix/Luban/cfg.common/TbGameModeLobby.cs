using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbGameModeLobby : BaseTable
{
	private readonly Dictionary<int, GameModeLobby> _dataMap;

	private readonly List<GameModeLobby> _dataList;

	public Dictionary<int, GameModeLobby> DataMap => _dataMap;

	public List<GameModeLobby> DataList => _dataList;

	public GameModeLobby this[int key] => _dataMap[key];

	public TbGameModeLobby(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, GameModeLobby>();
		_dataList = new List<GameModeLobby>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			GameModeLobby gameModeLobby = GameModeLobby.DeserializeGameModeLobby(_buf);
			_dataList.Add(gameModeLobby);
			_dataMap.Add(gameModeLobby.Id, gameModeLobby);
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

	public GameModeLobby GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public GameModeLobby Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (GameModeLobby data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
