using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.AI;

public class TbMonsterSkillGroupItem : BaseTable
{
	private readonly Dictionary<int, MonsterSkillGroupItem> _dataMap;

	private readonly List<MonsterSkillGroupItem> _dataList;

	public Dictionary<int, MonsterSkillGroupItem> DataMap => _dataMap;

	public List<MonsterSkillGroupItem> DataList => _dataList;

	public MonsterSkillGroupItem this[int key] => _dataMap[key];

	public TbMonsterSkillGroupItem(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, MonsterSkillGroupItem>();
		_dataList = new List<MonsterSkillGroupItem>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			MonsterSkillGroupItem monsterSkillGroupItem = MonsterSkillGroupItem.DeserializeMonsterSkillGroupItem(_buf);
			_dataList.Add(monsterSkillGroupItem);
			_dataMap.Add(monsterSkillGroupItem.Id, monsterSkillGroupItem);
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

	public MonsterSkillGroupItem GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public MonsterSkillGroupItem Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (MonsterSkillGroupItem data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
