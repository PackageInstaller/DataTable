using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbRoleSkin : BaseTable
{
	private readonly Dictionary<int, RoleSkin> _dataMap;

	private readonly List<RoleSkin> _dataList;

	public Dictionary<int, RoleSkin> DataMap => _dataMap;

	public List<RoleSkin> DataList => _dataList;

	public RoleSkin this[int key] => _dataMap[key];

	public TbRoleSkin(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, RoleSkin>();
		_dataList = new List<RoleSkin>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			RoleSkin roleSkin = RoleSkin.DeserializeRoleSkin(_buf);
			_dataList.Add(roleSkin);
			_dataMap.Add(roleSkin.Id, roleSkin);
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

	public RoleSkin GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public RoleSkin Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (RoleSkin data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
