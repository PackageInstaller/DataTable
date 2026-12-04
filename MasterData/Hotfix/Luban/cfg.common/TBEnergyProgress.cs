using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TBEnergyProgress : BaseTable
{
	private readonly Dictionary<int, EnergyProgressConfig> _dataMap;

	private readonly List<EnergyProgressConfig> _dataList;

	public Dictionary<int, EnergyProgressConfig> DataMap => _dataMap;

	public List<EnergyProgressConfig> DataList => _dataList;

	public EnergyProgressConfig this[int key] => _dataMap[key];

	public TBEnergyProgress(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, EnergyProgressConfig>();
		_dataList = new List<EnergyProgressConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			EnergyProgressConfig energyProgressConfig = EnergyProgressConfig.DeserializeEnergyProgressConfig(_buf);
			_dataList.Add(energyProgressConfig);
			_dataMap.Add(energyProgressConfig.Id, energyProgressConfig);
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

	public EnergyProgressConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public EnergyProgressConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (EnergyProgressConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
