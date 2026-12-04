using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.client;

public class TbResourceBar : BaseTable
{
	private readonly Dictionary<int, ResourceBar> _dataMap;

	private readonly List<ResourceBar> _dataList;

	public Dictionary<int, ResourceBar> DataMap => _dataMap;

	public List<ResourceBar> DataList => _dataList;

	public ResourceBar this[int key] => _dataMap[key];

	public TbResourceBar(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, ResourceBar>();
		_dataList = new List<ResourceBar>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			ResourceBar resourceBar = ResourceBar.DeserializeResourceBar(_buf);
			_dataList.Add(resourceBar);
			_dataMap.Add(resourceBar.Id, resourceBar);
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

	public ResourceBar GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public ResourceBar Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (ResourceBar data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
