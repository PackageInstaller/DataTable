using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbRedDotConfig : BaseTable
{
	private readonly Dictionary<int, RedDotConfig> _dataMap;

	private readonly List<RedDotConfig> _dataList;

	public Dictionary<int, RedDotConfig> DataMap => _dataMap;

	public List<RedDotConfig> DataList => _dataList;

	public RedDotConfig this[int key] => _dataMap[key];

	public TbRedDotConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, RedDotConfig>();
		_dataList = new List<RedDotConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			RedDotConfig redDotConfig = RedDotConfig.DeserializeRedDotConfig(_buf);
			_dataList.Add(redDotConfig);
			_dataMap.Add(redDotConfig.Id, redDotConfig);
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

	public RedDotConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public RedDotConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (RedDotConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
