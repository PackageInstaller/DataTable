using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbChaRotate : BaseTable
{
	private readonly Dictionary<int, ChaRotate> _dataMap;

	private readonly List<ChaRotate> _dataList;

	public Dictionary<int, ChaRotate> DataMap => _dataMap;

	public List<ChaRotate> DataList => _dataList;

	public ChaRotate this[int key] => _dataMap[key];

	public TbChaRotate(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, ChaRotate>();
		_dataList = new List<ChaRotate>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			ChaRotate chaRotate = ChaRotate.DeserializeChaRotate(_buf);
			_dataList.Add(chaRotate);
			_dataMap.Add(chaRotate.Id, chaRotate);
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

	public ChaRotate GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public ChaRotate Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (ChaRotate data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
