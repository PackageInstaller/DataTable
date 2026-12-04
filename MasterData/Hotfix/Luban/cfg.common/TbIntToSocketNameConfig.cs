using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbIntToSocketNameConfig : BaseTable
{
	private readonly Dictionary<int, IntToSocketNameConfig> _dataMap;

	private readonly List<IntToSocketNameConfig> _dataList;

	public Dictionary<int, IntToSocketNameConfig> DataMap => _dataMap;

	public List<IntToSocketNameConfig> DataList => _dataList;

	public IntToSocketNameConfig this[int key] => _dataMap[key];

	public TbIntToSocketNameConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, IntToSocketNameConfig>();
		_dataList = new List<IntToSocketNameConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			IntToSocketNameConfig intToSocketNameConfig = IntToSocketNameConfig.DeserializeIntToSocketNameConfig(_buf);
			_dataList.Add(intToSocketNameConfig);
			_dataMap.Add(intToSocketNameConfig.Id, intToSocketNameConfig);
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

	public IntToSocketNameConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public IntToSocketNameConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (IntToSocketNameConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
