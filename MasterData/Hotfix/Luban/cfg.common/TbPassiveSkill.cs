using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbPassiveSkill : BaseTable
{
	private readonly Dictionary<int, PassiveSkill> _dataMap;

	private readonly List<PassiveSkill> _dataList;

	public Dictionary<int, PassiveSkill> DataMap => _dataMap;

	public List<PassiveSkill> DataList => _dataList;

	public PassiveSkill this[int key] => _dataMap[key];

	public TbPassiveSkill(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, PassiveSkill>();
		_dataList = new List<PassiveSkill>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			PassiveSkill passiveSkill = PassiveSkill.DeserializePassiveSkill(_buf);
			_dataList.Add(passiveSkill);
			_dataMap.Add(passiveSkill.Id, passiveSkill);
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

	public PassiveSkill GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public PassiveSkill Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (PassiveSkill data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
