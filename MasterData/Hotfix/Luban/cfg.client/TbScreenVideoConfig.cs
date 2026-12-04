using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.client;

public class TbScreenVideoConfig : BaseTable
{
	private readonly Dictionary<int, ScreenVideoConfig> _dataMap;

	private readonly List<ScreenVideoConfig> _dataList;

	public Dictionary<int, ScreenVideoConfig> DataMap => _dataMap;

	public List<ScreenVideoConfig> DataList => _dataList;

	public ScreenVideoConfig this[int key] => _dataMap[key];

	public TbScreenVideoConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, ScreenVideoConfig>();
		_dataList = new List<ScreenVideoConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			ScreenVideoConfig screenVideoConfig = ScreenVideoConfig.DeserializeScreenVideoConfig(_buf);
			_dataList.Add(screenVideoConfig);
			_dataMap.Add(screenVideoConfig.Id, screenVideoConfig);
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

	public ScreenVideoConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public ScreenVideoConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (ScreenVideoConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
