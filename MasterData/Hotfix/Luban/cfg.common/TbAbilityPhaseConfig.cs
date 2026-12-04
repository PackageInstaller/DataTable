using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbAbilityPhaseConfig : BaseTable
{
	private readonly Dictionary<int, AbilityPhaseConfig> _dataMap;

	private readonly List<AbilityPhaseConfig> _dataList;

	public Dictionary<int, AbilityPhaseConfig> DataMap => _dataMap;

	public List<AbilityPhaseConfig> DataList => _dataList;

	public AbilityPhaseConfig this[int key] => _dataMap[key];

	public TbAbilityPhaseConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, AbilityPhaseConfig>();
		_dataList = new List<AbilityPhaseConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			AbilityPhaseConfig abilityPhaseConfig = AbilityPhaseConfig.DeserializeAbilityPhaseConfig(_buf);
			_dataList.Add(abilityPhaseConfig);
			_dataMap.Add(abilityPhaseConfig.Id, abilityPhaseConfig);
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

	public AbilityPhaseConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public AbilityPhaseConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (AbilityPhaseConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
