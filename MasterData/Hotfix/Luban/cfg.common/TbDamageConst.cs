using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbDamageConst : BaseTable
{
	private readonly Dictionary<int, DamageConst> _dataMap;

	private readonly List<DamageConst> _dataList;

	public Dictionary<int, DamageConst> DataMap => _dataMap;

	public List<DamageConst> DataList => _dataList;

	public DamageConst this[int key] => _dataMap[key];

	public TbDamageConst(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, DamageConst>();
		_dataList = new List<DamageConst>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			DamageConst damageConst = DamageConst.DeserializeDamageConst(_buf);
			_dataList.Add(damageConst);
			_dataMap.Add(damageConst.Id, damageConst);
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

	public DamageConst GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public DamageConst Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (DamageConst data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
