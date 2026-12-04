using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbInteractStateAttach : BaseTable
{
	private readonly Dictionary<int, InteractStateAttach> _dataMap;

	private readonly List<InteractStateAttach> _dataList;

	public Dictionary<int, InteractStateAttach> DataMap => _dataMap;

	public List<InteractStateAttach> DataList => _dataList;

	public InteractStateAttach this[int key] => _dataMap[key];

	public TbInteractStateAttach(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, InteractStateAttach>();
		_dataList = new List<InteractStateAttach>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			InteractStateAttach interactStateAttach = InteractStateAttach.DeserializeInteractStateAttach(_buf);
			_dataList.Add(interactStateAttach);
			_dataMap.Add(interactStateAttach.Id, interactStateAttach);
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

	public InteractStateAttach GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public InteractStateAttach Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (InteractStateAttach data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
