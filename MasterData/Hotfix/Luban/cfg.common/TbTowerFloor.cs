using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbTowerFloor : BaseTable
{
	private readonly Dictionary<int, TowerFloor> _dataMap;

	private readonly List<TowerFloor> _dataList;

	public Dictionary<int, TowerFloor> DataMap => _dataMap;

	public List<TowerFloor> DataList => _dataList;

	public TowerFloor this[int key] => _dataMap[key];

	public TbTowerFloor(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, TowerFloor>();
		_dataList = new List<TowerFloor>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			TowerFloor towerFloor = TowerFloor.DeserializeTowerFloor(_buf);
			_dataList.Add(towerFloor);
			_dataMap.Add(towerFloor.Id, towerFloor);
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

	public TowerFloor GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public TowerFloor Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (TowerFloor data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
