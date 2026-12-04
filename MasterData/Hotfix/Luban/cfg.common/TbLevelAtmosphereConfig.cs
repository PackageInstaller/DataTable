using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbLevelAtmosphereConfig : BaseTable
{
	private readonly Dictionary<int, LevelAtmosphereConfig> _dataMap;

	private readonly List<LevelAtmosphereConfig> _dataList;

	public Dictionary<int, LevelAtmosphereConfig> DataMap => _dataMap;

	public List<LevelAtmosphereConfig> DataList => _dataList;

	public LevelAtmosphereConfig this[int key] => _dataMap[key];

	public TbLevelAtmosphereConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, LevelAtmosphereConfig>();
		_dataList = new List<LevelAtmosphereConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			LevelAtmosphereConfig levelAtmosphereConfig = LevelAtmosphereConfig.DeserializeLevelAtmosphereConfig(_buf);
			_dataList.Add(levelAtmosphereConfig);
			_dataMap.Add(levelAtmosphereConfig.ID, levelAtmosphereConfig);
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

	public LevelAtmosphereConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public LevelAtmosphereConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (LevelAtmosphereConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
