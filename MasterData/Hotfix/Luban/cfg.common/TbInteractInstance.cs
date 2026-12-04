using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbInteractInstance : BaseTable
{
	private readonly Dictionary<int, InteractInstance> _dataMap;

	private readonly List<InteractInstance> _dataList;

	public Dictionary<int, InteractInstance> DataMap => _dataMap;

	public List<InteractInstance> DataList => _dataList;

	public InteractInstance this[int key] => _dataMap[key];

	public TbInteractInstance(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, InteractInstance>();
		_dataList = new List<InteractInstance>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			InteractInstance interactInstance = InteractInstance.DeserializeInteractInstance(_buf);
			_dataList.Add(interactInstance);
			_dataMap.Add(interactInstance.Id, interactInstance);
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

	public InteractInstance GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public InteractInstance Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (InteractInstance data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
