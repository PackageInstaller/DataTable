using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.client;

public class TbNavigate : BaseTable
{
	private readonly Dictionary<int, Navigate> _dataMap;

	private readonly List<Navigate> _dataList;

	public Dictionary<int, Navigate> DataMap => _dataMap;

	public List<Navigate> DataList => _dataList;

	public Navigate this[int key] => _dataMap[key];

	public TbNavigate(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, Navigate>();
		_dataList = new List<Navigate>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			Navigate navigate = Navigate.DeserializeNavigate(_buf);
			_dataList.Add(navigate);
			_dataMap.Add(navigate.Id, navigate);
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

	public Navigate GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public Navigate Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (Navigate data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
