using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbCondition : BaseTable
{
	private readonly Dictionary<int, Condition> _dataMap;

	private readonly List<Condition> _dataList;

	public Dictionary<int, Condition> DataMap => _dataMap;

	public List<Condition> DataList => _dataList;

	public Condition this[int key] => _dataMap[key];

	public TbCondition(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, Condition>();
		_dataList = new List<Condition>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			Condition condition = Condition.DeserializeCondition(_buf);
			_dataList.Add(condition);
			_dataMap.Add(condition.Id, condition);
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

	public Condition GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public Condition Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (Condition data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
