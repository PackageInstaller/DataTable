using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.AI;

public class TbMonsterType : BaseTable
{
	private readonly List<MonsterType> _dataList;

	private Dictionary<int, MonsterType> _dataMap_id;

	private Dictionary<string, MonsterType> _dataMap_name;

	public List<MonsterType> DataList => _dataList;

	public TbMonsterType(ByteBuf _buf)
	{
		_dataList = new List<MonsterType>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			MonsterType item = MonsterType.DeserializeMonsterType(_buf);
			_dataList.Add(item);
		}
		_dataMap_id = new Dictionary<int, MonsterType>();
		_dataMap_name = new Dictionary<string, MonsterType>();
		foreach (MonsterType data in _dataList)
		{
			_dataMap_id.Add(data.Id, data);
			_dataMap_name.Add(data.Name, data);
		}
	}

	public MonsterType GetById(int key)
	{
		if (!_dataMap_id.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public MonsterType GetByName(string key)
	{
		if (!_dataMap_name.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void Release()
	{
		if (_dataList != null)
		{
			_dataList.Clear();
		}
	}

	public void ResolveRef(Tables tables)
	{
		foreach (MonsterType data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
