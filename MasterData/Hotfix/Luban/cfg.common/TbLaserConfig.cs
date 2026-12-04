using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbLaserConfig : BaseTable
{
	private readonly Dictionary<int, LaserConfig> _dataMap;

	private readonly List<LaserConfig> _dataList;

	public Dictionary<int, LaserConfig> DataMap => _dataMap;

	public List<LaserConfig> DataList => _dataList;

	public LaserConfig this[int key] => _dataMap[key];

	public TbLaserConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, LaserConfig>();
		_dataList = new List<LaserConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			LaserConfig laserConfig = LaserConfig.DeserializeLaserConfig(_buf);
			_dataList.Add(laserConfig);
			_dataMap.Add(laserConfig.Id, laserConfig);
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

	public LaserConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public LaserConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (LaserConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
