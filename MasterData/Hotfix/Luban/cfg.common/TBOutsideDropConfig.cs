using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TBOutsideDropConfig : BaseTable
{
	private readonly Dictionary<int, OutsideDropConfig> _dataMap;

	private readonly List<OutsideDropConfig> _dataList;

	public Dictionary<int, OutsideDropConfig> DataMap => _dataMap;

	public List<OutsideDropConfig> DataList => _dataList;

	public OutsideDropConfig this[int key] => _dataMap[key];

	public TBOutsideDropConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, OutsideDropConfig>();
		_dataList = new List<OutsideDropConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			OutsideDropConfig outsideDropConfig = OutsideDropConfig.DeserializeOutsideDropConfig(_buf);
			_dataList.Add(outsideDropConfig);
			_dataMap.Add(outsideDropConfig.Id, outsideDropConfig);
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

	public OutsideDropConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public OutsideDropConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (OutsideDropConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
