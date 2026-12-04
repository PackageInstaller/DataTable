using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbSkillGroupingLevel : BaseTable
{
	private readonly Dictionary<int, SkillGroupingLevel> _dataMap;

	private readonly List<SkillGroupingLevel> _dataList;

	public Dictionary<int, SkillGroupingLevel> DataMap => _dataMap;

	public List<SkillGroupingLevel> DataList => _dataList;

	public SkillGroupingLevel this[int key] => _dataMap[key];

	public TbSkillGroupingLevel(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, SkillGroupingLevel>();
		_dataList = new List<SkillGroupingLevel>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			SkillGroupingLevel skillGroupingLevel = SkillGroupingLevel.DeserializeSkillGroupingLevel(_buf);
			_dataList.Add(skillGroupingLevel);
			_dataMap.Add(skillGroupingLevel.BDLGroupID, skillGroupingLevel);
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

	public SkillGroupingLevel GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public SkillGroupingLevel Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (SkillGroupingLevel data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
