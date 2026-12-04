using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbMonsterInstance : BaseTable
{
	private readonly Dictionary<int, MonsterInstance> _dataMap;

	private readonly List<MonsterInstance> _dataList;

	public Dictionary<int, MonsterInstance> DataMap => _dataMap;

	public List<MonsterInstance> DataList => _dataList;

	public MonsterInstance this[int key] => _dataMap[key];

	public TbMonsterInstance(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, MonsterInstance>();
		_dataList = new List<MonsterInstance>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			MonsterInstance monsterInstance = MonsterInstance.DeserializeMonsterInstance(_buf);
			_dataList.Add(monsterInstance);
			_dataMap.Add(monsterInstance.Id, monsterInstance);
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

	public MonsterInstance GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public MonsterInstance Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (MonsterInstance data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
