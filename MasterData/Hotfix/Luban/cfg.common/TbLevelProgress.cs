using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbLevelProgress : BaseTable
{
	private readonly Dictionary<int, LevelProgress> _dataMap;

	private readonly List<LevelProgress> _dataList;

	public Dictionary<int, LevelProgress> DataMap => _dataMap;

	public List<LevelProgress> DataList => _dataList;

	public LevelProgress this[int key] => _dataMap[key];

	public TbLevelProgress(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, LevelProgress>();
		_dataList = new List<LevelProgress>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			LevelProgress levelProgress = LevelProgress.DeserializeLevelProgress(_buf);
			_dataList.Add(levelProgress);
			_dataMap.Add(levelProgress.Id, levelProgress);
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

	public LevelProgress GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public LevelProgress Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (LevelProgress data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
