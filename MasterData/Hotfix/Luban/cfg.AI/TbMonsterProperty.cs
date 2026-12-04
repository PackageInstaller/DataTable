using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.AI;

public class TbMonsterProperty : BaseTable
{
	private readonly Dictionary<int, MonsterProperty> _dataMap;

	private readonly List<MonsterProperty> _dataList;

	public Dictionary<int, MonsterProperty> DataMap => _dataMap;

	public List<MonsterProperty> DataList => _dataList;

	public MonsterProperty this[int key] => _dataMap[key];

	public TbMonsterProperty(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, MonsterProperty>();
		_dataList = new List<MonsterProperty>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			MonsterProperty monsterProperty = MonsterProperty.DeserializeMonsterProperty(_buf);
			_dataList.Add(monsterProperty);
			_dataMap.Add(monsterProperty.Id, monsterProperty);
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

	public MonsterProperty GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public MonsterProperty Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (MonsterProperty data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
