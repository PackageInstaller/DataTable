using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbLevelMission : BaseTable
{
	private readonly Dictionary<long, LevelMission> _dataMap;

	private readonly List<LevelMission> _dataList;

	public Dictionary<long, LevelMission> DataMap => _dataMap;

	public List<LevelMission> DataList => _dataList;

	public LevelMission this[long key] => _dataMap[key];

	public TbLevelMission(ByteBuf _buf)
	{
		_dataMap = new Dictionary<long, LevelMission>();
		_dataList = new List<LevelMission>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			LevelMission levelMission = LevelMission.DeserializeLevelMission(_buf);
			_dataList.Add(levelMission);
			_dataMap.Add(levelMission.ID, levelMission);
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

	public LevelMission GetOrDefault(long key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public LevelMission Get(long key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (LevelMission data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
