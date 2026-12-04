using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbLevelUnitBindInstance : BaseTable
{
	private readonly Dictionary<int, LevelUnitBindInstance> _dataMap;

	private readonly List<LevelUnitBindInstance> _dataList;

	public Dictionary<int, LevelUnitBindInstance> DataMap => _dataMap;

	public List<LevelUnitBindInstance> DataList => _dataList;

	public LevelUnitBindInstance this[int key] => _dataMap[key];

	public TbLevelUnitBindInstance(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, LevelUnitBindInstance>();
		_dataList = new List<LevelUnitBindInstance>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			LevelUnitBindInstance levelUnitBindInstance = LevelUnitBindInstance.DeserializeLevelUnitBindInstance(_buf);
			_dataList.Add(levelUnitBindInstance);
			_dataMap.Add(levelUnitBindInstance.Id, levelUnitBindInstance);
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

	public LevelUnitBindInstance GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public LevelUnitBindInstance Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (LevelUnitBindInstance data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
