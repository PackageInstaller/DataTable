using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbLevelMissionNavigation : BaseTable
{
	private readonly Dictionary<int, LevelMissionNavigation> _dataMap;

	private readonly List<LevelMissionNavigation> _dataList;

	public Dictionary<int, LevelMissionNavigation> DataMap => _dataMap;

	public List<LevelMissionNavigation> DataList => _dataList;

	public LevelMissionNavigation this[int key] => _dataMap[key];

	public TbLevelMissionNavigation(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, LevelMissionNavigation>();
		_dataList = new List<LevelMissionNavigation>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			LevelMissionNavigation levelMissionNavigation = LevelMissionNavigation.DeserializeLevelMissionNavigation(_buf);
			_dataList.Add(levelMissionNavigation);
			_dataMap.Add(levelMissionNavigation.ID, levelMissionNavigation);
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

	public LevelMissionNavigation GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public LevelMissionNavigation Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (LevelMissionNavigation data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
