using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbSkillPassiveCollocation : BaseTable
{
	private readonly Dictionary<int, SkillPassiveCollocation> _dataMap;

	private readonly List<SkillPassiveCollocation> _dataList;

	public Dictionary<int, SkillPassiveCollocation> DataMap => _dataMap;

	public List<SkillPassiveCollocation> DataList => _dataList;

	public SkillPassiveCollocation this[int key] => _dataMap[key];

	public TbSkillPassiveCollocation(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, SkillPassiveCollocation>();
		_dataList = new List<SkillPassiveCollocation>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			SkillPassiveCollocation skillPassiveCollocation = SkillPassiveCollocation.DeserializeSkillPassiveCollocation(_buf);
			_dataList.Add(skillPassiveCollocation);
			_dataMap.Add(skillPassiveCollocation.Id, skillPassiveCollocation);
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

	public SkillPassiveCollocation GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public SkillPassiveCollocation Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (SkillPassiveCollocation data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
