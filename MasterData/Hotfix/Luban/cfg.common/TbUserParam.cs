using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbUserParam : BaseTable
{
	private readonly Dictionary<int, UserParam> _dataMap;

	private readonly List<UserParam> _dataList;

	public Dictionary<int, UserParam> DataMap => _dataMap;

	public List<UserParam> DataList => _dataList;

	public UserParam this[int key] => _dataMap[key];

	public TbUserParam(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, UserParam>();
		_dataList = new List<UserParam>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			UserParam userParam = UserParam.DeserializeUserParam(_buf);
			_dataList.Add(userParam);
			_dataMap.Add(userParam.Id, userParam);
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

	public UserParam GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public UserParam Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (UserParam data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
