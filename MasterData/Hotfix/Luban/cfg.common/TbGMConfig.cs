using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbGMConfig : BaseTable
{
	private readonly Dictionary<string, GMConfig> _dataMap;

	private readonly List<GMConfig> _dataList;

	public Dictionary<string, GMConfig> DataMap => _dataMap;

	public List<GMConfig> DataList => _dataList;

	public GMConfig this[string key] => _dataMap[key];

	public TbGMConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<string, GMConfig>();
		_dataList = new List<GMConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			GMConfig gMConfig = GMConfig.DeserializeGMConfig(_buf);
			_dataList.Add(gMConfig);
			_dataMap.Add(gMConfig.Name, gMConfig);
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

	public GMConfig GetOrDefault(string key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public GMConfig Get(string key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (GMConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
