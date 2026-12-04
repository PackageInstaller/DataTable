using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbPassiveSkillGroupWeight : BaseTable
{
	private readonly Dictionary<int, PassiveSkillGroupWeight> _dataMap;

	private readonly List<PassiveSkillGroupWeight> _dataList;

	public Dictionary<int, PassiveSkillGroupWeight> DataMap => _dataMap;

	public List<PassiveSkillGroupWeight> DataList => _dataList;

	public PassiveSkillGroupWeight this[int key] => _dataMap[key];

	public TbPassiveSkillGroupWeight(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, PassiveSkillGroupWeight>();
		_dataList = new List<PassiveSkillGroupWeight>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			PassiveSkillGroupWeight passiveSkillGroupWeight = PassiveSkillGroupWeight.DeserializePassiveSkillGroupWeight(_buf);
			_dataList.Add(passiveSkillGroupWeight);
			_dataMap.Add(passiveSkillGroupWeight.Id, passiveSkillGroupWeight);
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

	public PassiveSkillGroupWeight GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public PassiveSkillGroupWeight Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (PassiveSkillGroupWeight data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
