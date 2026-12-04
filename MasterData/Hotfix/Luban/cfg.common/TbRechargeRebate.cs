using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbRechargeRebate : BaseTable
{
	private readonly Dictionary<int, RechargeRebate> _dataMap;

	private readonly List<RechargeRebate> _dataList;

	public Dictionary<int, RechargeRebate> DataMap => _dataMap;

	public List<RechargeRebate> DataList => _dataList;

	public RechargeRebate this[int key] => _dataMap[key];

	public TbRechargeRebate(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, RechargeRebate>();
		_dataList = new List<RechargeRebate>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			RechargeRebate rechargeRebate = RechargeRebate.DeserializeRechargeRebate(_buf);
			_dataList.Add(rechargeRebate);
			_dataMap.Add(rechargeRebate.Id, rechargeRebate);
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

	public RechargeRebate GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public RechargeRebate Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (RechargeRebate data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
