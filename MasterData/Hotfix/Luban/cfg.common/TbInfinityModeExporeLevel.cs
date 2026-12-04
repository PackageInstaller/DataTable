using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbInfinityModeExporeLevel : BaseTable
{
	private readonly Dictionary<int, InfinityModeExporeLevel> _dataMap;

	private readonly List<InfinityModeExporeLevel> _dataList;

	public Dictionary<int, InfinityModeExporeLevel> DataMap => _dataMap;

	public List<InfinityModeExporeLevel> DataList => _dataList;

	public InfinityModeExporeLevel this[int key] => _dataMap[key];

	public TbInfinityModeExporeLevel(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, InfinityModeExporeLevel>();
		_dataList = new List<InfinityModeExporeLevel>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			InfinityModeExporeLevel infinityModeExporeLevel = InfinityModeExporeLevel.DeserializeInfinityModeExporeLevel(_buf);
			_dataList.Add(infinityModeExporeLevel);
			_dataMap.Add(infinityModeExporeLevel.Id, infinityModeExporeLevel);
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

	public InfinityModeExporeLevel GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public InfinityModeExporeLevel Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (InfinityModeExporeLevel data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
