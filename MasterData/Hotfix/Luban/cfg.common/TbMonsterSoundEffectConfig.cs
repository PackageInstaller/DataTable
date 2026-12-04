using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbMonsterSoundEffectConfig : BaseTable
{
	private readonly Dictionary<int, MonsterSoundEffectConfig> _dataMap;

	private readonly List<MonsterSoundEffectConfig> _dataList;

	public Dictionary<int, MonsterSoundEffectConfig> DataMap => _dataMap;

	public List<MonsterSoundEffectConfig> DataList => _dataList;

	public MonsterSoundEffectConfig this[int key] => _dataMap[key];

	public TbMonsterSoundEffectConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, MonsterSoundEffectConfig>();
		_dataList = new List<MonsterSoundEffectConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			MonsterSoundEffectConfig monsterSoundEffectConfig = MonsterSoundEffectConfig.DeserializeMonsterSoundEffectConfig(_buf);
			_dataList.Add(monsterSoundEffectConfig);
			_dataMap.Add(monsterSoundEffectConfig.ID, monsterSoundEffectConfig);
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

	public MonsterSoundEffectConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public MonsterSoundEffectConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (MonsterSoundEffectConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
