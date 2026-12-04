using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbTowerMain : BaseTable
{
	private readonly Dictionary<int, TowerMain> _dataMap;

	private readonly List<TowerMain> _dataList;

	public Dictionary<int, TowerMain> DataMap => _dataMap;

	public List<TowerMain> DataList => _dataList;

	public TowerMain this[int key] => _dataMap[key];

	public TbTowerMain(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, TowerMain>();
		_dataList = new List<TowerMain>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			TowerMain towerMain = TowerMain.DeserializeTowerMain(_buf);
			_dataList.Add(towerMain);
			_dataMap.Add(towerMain.Id, towerMain);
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

	public TowerMain GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public TowerMain Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (TowerMain data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
