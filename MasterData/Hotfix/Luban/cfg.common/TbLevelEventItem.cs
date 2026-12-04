using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbLevelEventItem : BaseTable
{
	private readonly Dictionary<int, LevelEventItem> _dataMap;

	private readonly List<LevelEventItem> _dataList;

	public Dictionary<int, LevelEventItem> DataMap => _dataMap;

	public List<LevelEventItem> DataList => _dataList;

	public LevelEventItem this[int key] => _dataMap[key];

	public TbLevelEventItem(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, LevelEventItem>();
		_dataList = new List<LevelEventItem>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			LevelEventItem levelEventItem = LevelEventItem.DeserializeLevelEventItem(_buf);
			_dataList.Add(levelEventItem);
			_dataMap.Add(levelEventItem.Id, levelEventItem);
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

	public LevelEventItem GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public LevelEventItem Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (LevelEventItem data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
