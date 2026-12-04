using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbInfinityModeRewardPool : BaseTable
{
	private readonly Dictionary<int, InfinityModeRewardPool> _dataMap;

	private readonly List<InfinityModeRewardPool> _dataList;

	public Dictionary<int, InfinityModeRewardPool> DataMap => _dataMap;

	public List<InfinityModeRewardPool> DataList => _dataList;

	public InfinityModeRewardPool this[int key] => _dataMap[key];

	public TbInfinityModeRewardPool(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, InfinityModeRewardPool>();
		_dataList = new List<InfinityModeRewardPool>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			InfinityModeRewardPool infinityModeRewardPool = InfinityModeRewardPool.DeserializeInfinityModeRewardPool(_buf);
			_dataList.Add(infinityModeRewardPool);
			_dataMap.Add(infinityModeRewardPool.Id, infinityModeRewardPool);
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

	public InfinityModeRewardPool GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public InfinityModeRewardPool Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (InfinityModeRewardPool data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
