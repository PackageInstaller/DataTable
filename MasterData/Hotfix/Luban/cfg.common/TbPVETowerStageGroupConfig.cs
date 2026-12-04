using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbPVETowerStageGroupConfig : BaseTable
{
	private readonly Dictionary<int, PVETowerStageGroupConfig> _dataMap;

	private readonly List<PVETowerStageGroupConfig> _dataList;

	public Dictionary<int, PVETowerStageGroupConfig> DataMap => _dataMap;

	public List<PVETowerStageGroupConfig> DataList => _dataList;

	public PVETowerStageGroupConfig this[int key] => _dataMap[key];

	public TbPVETowerStageGroupConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, PVETowerStageGroupConfig>();
		_dataList = new List<PVETowerStageGroupConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			PVETowerStageGroupConfig pVETowerStageGroupConfig = PVETowerStageGroupConfig.DeserializePVETowerStageGroupConfig(_buf);
			_dataList.Add(pVETowerStageGroupConfig);
			_dataMap.Add(pVETowerStageGroupConfig.Id, pVETowerStageGroupConfig);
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

	public PVETowerStageGroupConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public PVETowerStageGroupConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (PVETowerStageGroupConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
