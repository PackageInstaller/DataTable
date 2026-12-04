using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbCreditBehaviorLimit : BaseTable
{
	private readonly Dictionary<int, CreditBehaviorLimit> _dataMap;

	private readonly List<CreditBehaviorLimit> _dataList;

	public Dictionary<int, CreditBehaviorLimit> DataMap => _dataMap;

	public List<CreditBehaviorLimit> DataList => _dataList;

	public CreditBehaviorLimit this[int key] => _dataMap[key];

	public TbCreditBehaviorLimit(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, CreditBehaviorLimit>();
		_dataList = new List<CreditBehaviorLimit>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			CreditBehaviorLimit creditBehaviorLimit = CreditBehaviorLimit.DeserializeCreditBehaviorLimit(_buf);
			_dataList.Add(creditBehaviorLimit);
			_dataMap.Add(creditBehaviorLimit.Id, creditBehaviorLimit);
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

	public CreditBehaviorLimit GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public CreditBehaviorLimit Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (CreditBehaviorLimit data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
