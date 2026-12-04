using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbMonsterGroupType : BaseTable
{
	private readonly Dictionary<int, MonsterGroupType> _dataMap;

	private readonly List<MonsterGroupType> _dataList;

	public Dictionary<int, MonsterGroupType> DataMap => _dataMap;

	public List<MonsterGroupType> DataList => _dataList;

	public MonsterGroupType this[int key] => _dataMap[key];

	public TbMonsterGroupType(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, MonsterGroupType>();
		_dataList = new List<MonsterGroupType>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			MonsterGroupType monsterGroupType = MonsterGroupType.DeserializeMonsterGroupType(_buf);
			_dataList.Add(monsterGroupType);
			_dataMap.Add(monsterGroupType.Id, monsterGroupType);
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

	public MonsterGroupType GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public MonsterGroupType Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (MonsterGroupType data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
