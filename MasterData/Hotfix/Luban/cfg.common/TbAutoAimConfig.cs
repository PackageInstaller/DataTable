using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbAutoAimConfig : BaseTable
{
	private readonly Dictionary<int, AutoAimConfig> _dataMap;

	private readonly List<AutoAimConfig> _dataList;

	public Dictionary<int, AutoAimConfig> DataMap => _dataMap;

	public List<AutoAimConfig> DataList => _dataList;

	public AutoAimConfig this[int key] => _dataMap[key];

	public TbAutoAimConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, AutoAimConfig>();
		_dataList = new List<AutoAimConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			AutoAimConfig autoAimConfig = AutoAimConfig.DeserializeAutoAimConfig(_buf);
			_dataList.Add(autoAimConfig);
			_dataMap.Add(autoAimConfig.Id, autoAimConfig);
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

	public AutoAimConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public AutoAimConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (AutoAimConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
