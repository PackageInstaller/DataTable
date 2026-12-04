using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbCreditBehaviorEvent : BaseTable
{
	private readonly Dictionary<int, CreditBehaviorEvent> _dataMap;

	private readonly List<CreditBehaviorEvent> _dataList;

	public Dictionary<int, CreditBehaviorEvent> DataMap => _dataMap;

	public List<CreditBehaviorEvent> DataList => _dataList;

	public CreditBehaviorEvent this[int key] => _dataMap[key];

	public TbCreditBehaviorEvent(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, CreditBehaviorEvent>();
		_dataList = new List<CreditBehaviorEvent>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			CreditBehaviorEvent creditBehaviorEvent = CreditBehaviorEvent.DeserializeCreditBehaviorEvent(_buf);
			_dataList.Add(creditBehaviorEvent);
			_dataMap.Add(creditBehaviorEvent.Id, creditBehaviorEvent);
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

	public CreditBehaviorEvent GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public CreditBehaviorEvent Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (CreditBehaviorEvent data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
