using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbTowerRewardPool : BaseTable
{
	private readonly Dictionary<int, TowerRewardPool> _dataMap;

	private readonly List<TowerRewardPool> _dataList;

	public Dictionary<int, TowerRewardPool> DataMap => _dataMap;

	public List<TowerRewardPool> DataList => _dataList;

	public TowerRewardPool this[int key] => _dataMap[key];

	public TbTowerRewardPool(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, TowerRewardPool>();
		_dataList = new List<TowerRewardPool>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			TowerRewardPool towerRewardPool = TowerRewardPool.DeserializeTowerRewardPool(_buf);
			_dataList.Add(towerRewardPool);
			_dataMap.Add(towerRewardPool.Id, towerRewardPool);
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

	public TowerRewardPool GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public TowerRewardPool Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (TowerRewardPool data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
