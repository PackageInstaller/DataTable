using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbRegisterRegions : BaseTable
{
	private readonly Dictionary<int, RegisterRegions> _dataMap;

	private readonly List<RegisterRegions> _dataList;

	public Dictionary<int, RegisterRegions> DataMap => _dataMap;

	public List<RegisterRegions> DataList => _dataList;

	public RegisterRegions this[int key] => _dataMap[key];

	public TbRegisterRegions(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, RegisterRegions>();
		_dataList = new List<RegisterRegions>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			RegisterRegions registerRegions = RegisterRegions.DeserializeRegisterRegions(_buf);
			_dataList.Add(registerRegions);
			_dataMap.Add(registerRegions.Id, registerRegions);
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

	public RegisterRegions GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public RegisterRegions Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (RegisterRegions data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
