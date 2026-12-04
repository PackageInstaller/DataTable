using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbRecharge : BaseTable
{
	private readonly Dictionary<int, Recharge> _dataMap;

	private readonly List<Recharge> _dataList;

	public Dictionary<int, Recharge> DataMap => _dataMap;

	public List<Recharge> DataList => _dataList;

	public Recharge this[int key] => _dataMap[key];

	public TbRecharge(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, Recharge>();
		_dataList = new List<Recharge>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			Recharge recharge = Recharge.DeserializeRecharge(_buf);
			_dataList.Add(recharge);
			_dataMap.Add(recharge.Id, recharge);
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

	public Recharge GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public Recharge Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (Recharge data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
