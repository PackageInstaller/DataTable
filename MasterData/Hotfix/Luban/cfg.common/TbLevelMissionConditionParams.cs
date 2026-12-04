using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbLevelMissionConditionParams : BaseTable
{
	private readonly Dictionary<long, LevelMissionConditionParams> _dataMap;

	private readonly List<LevelMissionConditionParams> _dataList;

	public Dictionary<long, LevelMissionConditionParams> DataMap => _dataMap;

	public List<LevelMissionConditionParams> DataList => _dataList;

	public LevelMissionConditionParams this[long key] => _dataMap[key];

	public TbLevelMissionConditionParams(ByteBuf _buf)
	{
		_dataMap = new Dictionary<long, LevelMissionConditionParams>();
		_dataList = new List<LevelMissionConditionParams>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			LevelMissionConditionParams levelMissionConditionParams = LevelMissionConditionParams.DeserializeLevelMissionConditionParams(_buf);
			_dataList.Add(levelMissionConditionParams);
			_dataMap.Add(levelMissionConditionParams.ID, levelMissionConditionParams);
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

	public LevelMissionConditionParams GetOrDefault(long key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public LevelMissionConditionParams Get(long key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (LevelMissionConditionParams data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
