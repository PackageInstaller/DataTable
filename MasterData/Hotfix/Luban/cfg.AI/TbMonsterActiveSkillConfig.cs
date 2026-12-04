using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.AI;

public class TbMonsterActiveSkillConfig : BaseTable
{
	private readonly Dictionary<int, MonsterActiveSkillConfig> _dataMap;

	private readonly List<MonsterActiveSkillConfig> _dataList;

	public Dictionary<int, MonsterActiveSkillConfig> DataMap => _dataMap;

	public List<MonsterActiveSkillConfig> DataList => _dataList;

	public MonsterActiveSkillConfig this[int key] => _dataMap[key];

	public TbMonsterActiveSkillConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, MonsterActiveSkillConfig>();
		_dataList = new List<MonsterActiveSkillConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			MonsterActiveSkillConfig monsterActiveSkillConfig = MonsterActiveSkillConfig.DeserializeMonsterActiveSkillConfig(_buf);
			_dataList.Add(monsterActiveSkillConfig);
			_dataMap.Add(monsterActiveSkillConfig.Id, monsterActiveSkillConfig);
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

	public MonsterActiveSkillConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public MonsterActiveSkillConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (MonsterActiveSkillConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
