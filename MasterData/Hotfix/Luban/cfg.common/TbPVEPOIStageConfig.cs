using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbPVEPOIStageConfig : BaseTable
{
	private readonly Dictionary<int, PVEPOIStageConfig> _dataMap;

	private readonly List<PVEPOIStageConfig> _dataList;

	public Dictionary<int, PVEPOIStageConfig> DataMap => _dataMap;

	public List<PVEPOIStageConfig> DataList => _dataList;

	public PVEPOIStageConfig this[int key] => _dataMap[key];

	public TbPVEPOIStageConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, PVEPOIStageConfig>();
		_dataList = new List<PVEPOIStageConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			PVEPOIStageConfig pVEPOIStageConfig = PVEPOIStageConfig.DeserializePVEPOIStageConfig(_buf);
			_dataList.Add(pVEPOIStageConfig);
			_dataMap.Add(pVEPOIStageConfig.Id, pVEPOIStageConfig);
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

	public PVEPOIStageConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public PVEPOIStageConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (PVEPOIStageConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
