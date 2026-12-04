using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbInteractHandleState : BaseTable
{
	private readonly Dictionary<int, InteractHandleState> _dataMap;

	private readonly List<InteractHandleState> _dataList;

	public Dictionary<int, InteractHandleState> DataMap => _dataMap;

	public List<InteractHandleState> DataList => _dataList;

	public InteractHandleState this[int key] => _dataMap[key];

	public TbInteractHandleState(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, InteractHandleState>();
		_dataList = new List<InteractHandleState>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			InteractHandleState interactHandleState = InteractHandleState.DeserializeInteractHandleState(_buf);
			_dataList.Add(interactHandleState);
			_dataMap.Add(interactHandleState.Id, interactHandleState);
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

	public InteractHandleState GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public InteractHandleState Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (InteractHandleState data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
