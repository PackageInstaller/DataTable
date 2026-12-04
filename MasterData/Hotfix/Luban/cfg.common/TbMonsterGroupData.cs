using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbMonsterGroupData : BaseTable
{
	private readonly Dictionary<int, MonsterGroupData> _dataMap;

	private readonly List<MonsterGroupData> _dataList;

	public Dictionary<int, MonsterGroupData> DataMap => _dataMap;

	public List<MonsterGroupData> DataList => _dataList;

	public MonsterGroupData this[int key] => _dataMap[key];

	public TbMonsterGroupData(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, MonsterGroupData>();
		_dataList = new List<MonsterGroupData>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			MonsterGroupData monsterGroupData = MonsterGroupData.DeserializeMonsterGroupData(_buf);
			_dataList.Add(monsterGroupData);
			_dataMap.Add(monsterGroupData.Id, monsterGroupData);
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

	public MonsterGroupData GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public MonsterGroupData Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (MonsterGroupData data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
