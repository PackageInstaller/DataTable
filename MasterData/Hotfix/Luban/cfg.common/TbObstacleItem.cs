using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbObstacleItem : BaseTable
{
	private readonly Dictionary<int, ObstacleItem> _dataMap;

	private readonly List<ObstacleItem> _dataList;

	public Dictionary<int, ObstacleItem> DataMap => _dataMap;

	public List<ObstacleItem> DataList => _dataList;

	public ObstacleItem this[int key] => _dataMap[key];

	public TbObstacleItem(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, ObstacleItem>();
		_dataList = new List<ObstacleItem>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			ObstacleItem obstacleItem = ObstacleItem.DeserializeObstacleItem(_buf);
			_dataList.Add(obstacleItem);
			_dataMap.Add(obstacleItem.Id, obstacleItem);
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

	public ObstacleItem GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public ObstacleItem Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (ObstacleItem data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
