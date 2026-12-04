using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbPVEPOIStageGroupConfig : BaseTable
{
	private readonly Dictionary<int, PVEPOIStageGroupConfig> _dataMap;

	private readonly List<PVEPOIStageGroupConfig> _dataList;

	public Dictionary<int, PVEPOIStageGroupConfig> DataMap => _dataMap;

	public List<PVEPOIStageGroupConfig> DataList => _dataList;

	public PVEPOIStageGroupConfig this[int key] => _dataMap[key];

	public TbPVEPOIStageGroupConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, PVEPOIStageGroupConfig>();
		_dataList = new List<PVEPOIStageGroupConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			PVEPOIStageGroupConfig pVEPOIStageGroupConfig = PVEPOIStageGroupConfig.DeserializePVEPOIStageGroupConfig(_buf);
			_dataList.Add(pVEPOIStageGroupConfig);
			_dataMap.Add(pVEPOIStageGroupConfig.Id, pVEPOIStageGroupConfig);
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

	public PVEPOIStageGroupConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public PVEPOIStageGroupConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (PVEPOIStageGroupConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
