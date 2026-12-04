using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbCompositeOrganInstance : BaseTable
{
	private readonly Dictionary<int, CompositeOrganInstance> _dataMap;

	private readonly List<CompositeOrganInstance> _dataList;

	public Dictionary<int, CompositeOrganInstance> DataMap => _dataMap;

	public List<CompositeOrganInstance> DataList => _dataList;

	public CompositeOrganInstance this[int key] => _dataMap[key];

	public TbCompositeOrganInstance(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, CompositeOrganInstance>();
		_dataList = new List<CompositeOrganInstance>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			CompositeOrganInstance compositeOrganInstance = CompositeOrganInstance.DeserializeCompositeOrganInstance(_buf);
			_dataList.Add(compositeOrganInstance);
			_dataMap.Add(compositeOrganInstance.Id, compositeOrganInstance);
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

	public CompositeOrganInstance GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public CompositeOrganInstance Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (CompositeOrganInstance data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
