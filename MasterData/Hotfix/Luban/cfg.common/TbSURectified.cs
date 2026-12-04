using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbSURectified : BaseTable
{
	private readonly Dictionary<int, SURectified> _dataMap;

	private readonly List<SURectified> _dataList;

	public Dictionary<int, SURectified> DataMap => _dataMap;

	public List<SURectified> DataList => _dataList;

	public SURectified this[int key] => _dataMap[key];

	public TbSURectified(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, SURectified>();
		_dataList = new List<SURectified>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			SURectified sURectified = SURectified.DeserializeSURectified(_buf);
			_dataList.Add(sURectified);
			_dataMap.Add(sURectified.Id, sURectified);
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

	public SURectified GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public SURectified Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (SURectified data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
