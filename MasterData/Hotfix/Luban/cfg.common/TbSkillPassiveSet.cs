using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbSkillPassiveSet : BaseTable
{
	private readonly Dictionary<int, SkillPassiveSet> _dataMap;

	private readonly List<SkillPassiveSet> _dataList;

	public Dictionary<int, SkillPassiveSet> DataMap => _dataMap;

	public List<SkillPassiveSet> DataList => _dataList;

	public SkillPassiveSet this[int key] => _dataMap[key];

	public TbSkillPassiveSet(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, SkillPassiveSet>();
		_dataList = new List<SkillPassiveSet>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			SkillPassiveSet skillPassiveSet = SkillPassiveSet.DeserializeSkillPassiveSet(_buf);
			_dataList.Add(skillPassiveSet);
			_dataMap.Add(skillPassiveSet.Id, skillPassiveSet);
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

	public SkillPassiveSet GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public SkillPassiveSet Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (SkillPassiveSet data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
