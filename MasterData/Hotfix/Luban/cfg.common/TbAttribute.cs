using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbAttribute : BaseTable
{
	private readonly Dictionary<int, Attribute> _dataMap;

	private readonly List<Attribute> _dataList;

	public Dictionary<int, Attribute> DataMap => _dataMap;

	public List<Attribute> DataList => _dataList;

	public Attribute this[int key] => _dataMap[key];

	public TbAttribute(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, Attribute>();
		_dataList = new List<Attribute>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			Attribute attribute = Attribute.DeserializeAttribute(_buf);
			_dataList.Add(attribute);
			_dataMap.Add(attribute.Id, attribute);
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

	public Attribute GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public Attribute Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (Attribute data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
