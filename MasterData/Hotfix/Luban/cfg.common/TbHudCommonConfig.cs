using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbHudCommonConfig : BaseTable
{
	private readonly Dictionary<int, HudCommonConfig> _dataMap;

	private readonly List<HudCommonConfig> _dataList;

	public Dictionary<int, HudCommonConfig> DataMap => _dataMap;

	public List<HudCommonConfig> DataList => _dataList;

	public HudCommonConfig this[int key] => _dataMap[key];

	public TbHudCommonConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, HudCommonConfig>();
		_dataList = new List<HudCommonConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			HudCommonConfig hudCommonConfig = HudCommonConfig.DeserializeHudCommonConfig(_buf);
			_dataList.Add(hudCommonConfig);
			_dataMap.Add(hudCommonConfig.ID, hudCommonConfig);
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

	public HudCommonConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public HudCommonConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (HudCommonConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
