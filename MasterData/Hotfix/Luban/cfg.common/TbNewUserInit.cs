using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbNewUserInit : BaseTable
{
	private readonly Dictionary<int, NewUserInit> _dataMap;

	private readonly List<NewUserInit> _dataList;

	public Dictionary<int, NewUserInit> DataMap => _dataMap;

	public List<NewUserInit> DataList => _dataList;

	public NewUserInit this[int key] => _dataMap[key];

	public TbNewUserInit(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, NewUserInit>();
		_dataList = new List<NewUserInit>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			NewUserInit newUserInit = NewUserInit.DeserializeNewUserInit(_buf);
			_dataList.Add(newUserInit);
			_dataMap.Add(newUserInit.Id, newUserInit);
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

	public NewUserInit GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public NewUserInit Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (NewUserInit data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
