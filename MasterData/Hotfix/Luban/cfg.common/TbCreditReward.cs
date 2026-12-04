using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbCreditReward : BaseTable
{
	private readonly Dictionary<int, CreditReward> _dataMap;

	private readonly List<CreditReward> _dataList;

	public Dictionary<int, CreditReward> DataMap => _dataMap;

	public List<CreditReward> DataList => _dataList;

	public CreditReward this[int key] => _dataMap[key];

	public TbCreditReward(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, CreditReward>();
		_dataList = new List<CreditReward>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			CreditReward creditReward = CreditReward.DeserializeCreditReward(_buf);
			_dataList.Add(creditReward);
			_dataMap.Add(creditReward.Id, creditReward);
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

	public CreditReward GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public CreditReward Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (CreditReward data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
