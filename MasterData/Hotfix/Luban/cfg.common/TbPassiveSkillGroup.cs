using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbPassiveSkillGroup : BaseTable
{
	private readonly Dictionary<int, PassiveSkillGroup> _dataMap;

	private readonly List<PassiveSkillGroup> _dataList;

	public Dictionary<int, PassiveSkillGroup> DataMap => _dataMap;

	public List<PassiveSkillGroup> DataList => _dataList;

	public PassiveSkillGroup this[int key] => _dataMap[key];

	public TbPassiveSkillGroup(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, PassiveSkillGroup>();
		_dataList = new List<PassiveSkillGroup>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			PassiveSkillGroup passiveSkillGroup = PassiveSkillGroup.DeserializePassiveSkillGroup(_buf);
			_dataList.Add(passiveSkillGroup);
			_dataMap.Add(passiveSkillGroup.Id, passiveSkillGroup);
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

	public PassiveSkillGroup GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public PassiveSkillGroup Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (PassiveSkillGroup data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
