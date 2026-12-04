using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbConditionCheck : BaseTable
{
	private readonly Dictionary<int, ConditionCheck> _dataMap;

	private readonly List<ConditionCheck> _dataList;

	public Dictionary<int, ConditionCheck> DataMap => _dataMap;

	public List<ConditionCheck> DataList => _dataList;

	public ConditionCheck this[int key] => _dataMap[key];

	public TbConditionCheck(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, ConditionCheck>();
		_dataList = new List<ConditionCheck>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			ConditionCheck conditionCheck = ConditionCheck.DeserializeConditionCheck(_buf);
			_dataList.Add(conditionCheck);
			_dataMap.Add(conditionCheck.Id, conditionCheck);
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

	public ConditionCheck GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public ConditionCheck Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (ConditionCheck data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
