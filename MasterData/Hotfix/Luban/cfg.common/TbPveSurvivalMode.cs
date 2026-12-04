using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbPveSurvivalMode : BaseTable
{
	private readonly Dictionary<int, PveSurvivalMode> _dataMap;

	private readonly List<PveSurvivalMode> _dataList;

	public Dictionary<int, PveSurvivalMode> DataMap => _dataMap;

	public List<PveSurvivalMode> DataList => _dataList;

	public PveSurvivalMode this[int key] => _dataMap[key];

	public TbPveSurvivalMode(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, PveSurvivalMode>();
		_dataList = new List<PveSurvivalMode>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			PveSurvivalMode pveSurvivalMode = PveSurvivalMode.DeserializePveSurvivalMode(_buf);
			_dataList.Add(pveSurvivalMode);
			_dataMap.Add(pveSurvivalMode.Id, pveSurvivalMode);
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

	public PveSurvivalMode GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public PveSurvivalMode Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (PveSurvivalMode data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
