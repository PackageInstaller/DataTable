using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbInfinityModeLevel : BaseTable
{
	private readonly Dictionary<int, InfinityModeLevel> _dataMap;

	private readonly List<InfinityModeLevel> _dataList;

	public Dictionary<int, InfinityModeLevel> DataMap => _dataMap;

	public List<InfinityModeLevel> DataList => _dataList;

	public InfinityModeLevel this[int key] => _dataMap[key];

	public TbInfinityModeLevel(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, InfinityModeLevel>();
		_dataList = new List<InfinityModeLevel>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			InfinityModeLevel infinityModeLevel = InfinityModeLevel.DeserializeInfinityModeLevel(_buf);
			_dataList.Add(infinityModeLevel);
			_dataMap.Add(infinityModeLevel.Id, infinityModeLevel);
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

	public InfinityModeLevel GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public InfinityModeLevel Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (InfinityModeLevel data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
