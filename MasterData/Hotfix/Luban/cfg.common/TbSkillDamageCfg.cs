using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbSkillDamageCfg : BaseTable
{
	private readonly Dictionary<int, SkillDamageCfg> _dataMap;

	private readonly List<SkillDamageCfg> _dataList;

	public Dictionary<int, SkillDamageCfg> DataMap => _dataMap;

	public List<SkillDamageCfg> DataList => _dataList;

	public SkillDamageCfg this[int key] => _dataMap[key];

	public TbSkillDamageCfg(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, SkillDamageCfg>();
		_dataList = new List<SkillDamageCfg>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			SkillDamageCfg skillDamageCfg = SkillDamageCfg.DeserializeSkillDamageCfg(_buf);
			_dataList.Add(skillDamageCfg);
			_dataMap.Add(skillDamageCfg.Id, skillDamageCfg);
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

	public SkillDamageCfg GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public SkillDamageCfg Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (SkillDamageCfg data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
