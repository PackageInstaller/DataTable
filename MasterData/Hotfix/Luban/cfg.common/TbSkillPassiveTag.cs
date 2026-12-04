using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbSkillPassiveTag : BaseTable
{
	private readonly Dictionary<int, SkillPassiveTag> _dataMap;

	private readonly List<SkillPassiveTag> _dataList;

	public Dictionary<int, SkillPassiveTag> DataMap => _dataMap;

	public List<SkillPassiveTag> DataList => _dataList;

	public SkillPassiveTag this[int key] => _dataMap[key];

	public TbSkillPassiveTag(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, SkillPassiveTag>();
		_dataList = new List<SkillPassiveTag>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			SkillPassiveTag skillPassiveTag = SkillPassiveTag.DeserializeSkillPassiveTag(_buf);
			_dataList.Add(skillPassiveTag);
			_dataMap.Add(skillPassiveTag.Id, skillPassiveTag);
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

	public SkillPassiveTag GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public SkillPassiveTag Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (SkillPassiveTag data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
