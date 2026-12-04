using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbMonsterAttribute : BaseTable
{
	private readonly Dictionary<int, MonsterAttribute> _dataMap;

	private readonly List<MonsterAttribute> _dataList;

	public Dictionary<int, MonsterAttribute> DataMap => _dataMap;

	public List<MonsterAttribute> DataList => _dataList;

	public MonsterAttribute this[int key] => _dataMap[key];

	public TbMonsterAttribute(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, MonsterAttribute>();
		_dataList = new List<MonsterAttribute>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			MonsterAttribute monsterAttribute = MonsterAttribute.DeserializeMonsterAttribute(_buf);
			_dataList.Add(monsterAttribute);
			_dataMap.Add(monsterAttribute.Id, monsterAttribute);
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

	public MonsterAttribute GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public MonsterAttribute Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (MonsterAttribute data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
