using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbTowerRewardRes : BaseTable
{
	private readonly Dictionary<int, TowerRewardRes> _dataMap;

	private readonly List<TowerRewardRes> _dataList;

	public Dictionary<int, TowerRewardRes> DataMap => _dataMap;

	public List<TowerRewardRes> DataList => _dataList;

	public TowerRewardRes this[int key] => _dataMap[key];

	public TbTowerRewardRes(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, TowerRewardRes>();
		_dataList = new List<TowerRewardRes>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			TowerRewardRes towerRewardRes = TowerRewardRes.DeserializeTowerRewardRes(_buf);
			_dataList.Add(towerRewardRes);
			_dataMap.Add(towerRewardRes.Id, towerRewardRes);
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

	public TowerRewardRes GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public TowerRewardRes Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (TowerRewardRes data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
