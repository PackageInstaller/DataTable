using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.client;

public class TbErrorCode : BaseTable
{
	private readonly Dictionary<int, ErrorCode> _dataMap;

	private readonly List<ErrorCode> _dataList;

	public Dictionary<int, ErrorCode> DataMap => _dataMap;

	public List<ErrorCode> DataList => _dataList;

	public ErrorCode this[int key] => _dataMap[key];

	public TbErrorCode(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, ErrorCode>();
		_dataList = new List<ErrorCode>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			ErrorCode errorCode = ErrorCode.DeserializeErrorCode(_buf);
			_dataList.Add(errorCode);
			_dataMap.Add(errorCode.Id, errorCode);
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

	public ErrorCode GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public ErrorCode Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (ErrorCode data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
