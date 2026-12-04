using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.client;

public class TbTipsConfig : BaseTable
{
	private readonly Dictionary<int, TipsConfig> _dataMap;

	private readonly List<TipsConfig> _dataList;

	public Dictionary<int, TipsConfig> DataMap => _dataMap;

	public List<TipsConfig> DataList => _dataList;

	public TipsConfig this[int key] => _dataMap[key];

	public TbTipsConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, TipsConfig>();
		_dataList = new List<TipsConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			TipsConfig tipsConfig = TipsConfig.DeserializeTipsConfig(_buf);
			_dataList.Add(tipsConfig);
			_dataMap.Add(tipsConfig.Id, tipsConfig);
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

	public TipsConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public TipsConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (TipsConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
