using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbPVETowerStageConfig : BaseTable
{
	private readonly Dictionary<int, PVETowerStageConfig> _dataMap;

	private readonly List<PVETowerStageConfig> _dataList;

	public Dictionary<int, PVETowerStageConfig> DataMap => _dataMap;

	public List<PVETowerStageConfig> DataList => _dataList;

	public PVETowerStageConfig this[int key] => _dataMap[key];

	public TbPVETowerStageConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, PVETowerStageConfig>();
		_dataList = new List<PVETowerStageConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			PVETowerStageConfig pVETowerStageConfig = PVETowerStageConfig.DeserializePVETowerStageConfig(_buf);
			_dataList.Add(pVETowerStageConfig);
			_dataMap.Add(pVETowerStageConfig.Id, pVETowerStageConfig);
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

	public PVETowerStageConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public PVETowerStageConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (PVETowerStageConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
