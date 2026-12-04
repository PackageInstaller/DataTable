using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbSkillActionConfig : BaseTable
{
	private readonly Dictionary<int, SkillActionConfig> _dataMap;

	private readonly List<SkillActionConfig> _dataList;

	public Dictionary<int, SkillActionConfig> DataMap => _dataMap;

	public List<SkillActionConfig> DataList => _dataList;

	public SkillActionConfig this[int key] => _dataMap[key];

	public TbSkillActionConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, SkillActionConfig>();
		_dataList = new List<SkillActionConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			SkillActionConfig skillActionConfig = SkillActionConfig.DeserializeSkillActionConfig(_buf);
			_dataList.Add(skillActionConfig);
			_dataMap.Add(skillActionConfig.Id, skillActionConfig);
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

	public SkillActionConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public SkillActionConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (SkillActionConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
