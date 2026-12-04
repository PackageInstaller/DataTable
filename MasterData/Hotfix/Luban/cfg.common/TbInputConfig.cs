using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbInputConfig : BaseTable
{
	private readonly Dictionary<int, InputConfig> _dataMap;

	private readonly List<InputConfig> _dataList;

	public Dictionary<int, InputConfig> DataMap => _dataMap;

	public List<InputConfig> DataList => _dataList;

	public InputConfig this[int key] => _dataMap[key];

	public TbInputConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, InputConfig>();
		_dataList = new List<InputConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			InputConfig inputConfig = InputConfig.DeserializeInputConfig(_buf);
			_dataList.Add(inputConfig);
			_dataMap.Add(inputConfig.Id, inputConfig);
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

	public InputConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public InputConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (InputConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
