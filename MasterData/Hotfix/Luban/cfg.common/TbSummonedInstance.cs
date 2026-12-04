using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbSummonedInstance : BaseTable
{
	private readonly Dictionary<int, SummonedInstance> _dataMap;

	private readonly List<SummonedInstance> _dataList;

	public Dictionary<int, SummonedInstance> DataMap => _dataMap;

	public List<SummonedInstance> DataList => _dataList;

	public SummonedInstance this[int key] => _dataMap[key];

	public TbSummonedInstance(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, SummonedInstance>();
		_dataList = new List<SummonedInstance>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			SummonedInstance summonedInstance = SummonedInstance.DeserializeSummonedInstance(_buf);
			_dataList.Add(summonedInstance);
			_dataMap.Add(summonedInstance.Id, summonedInstance);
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

	public SummonedInstance GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public SummonedInstance Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (SummonedInstance data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
