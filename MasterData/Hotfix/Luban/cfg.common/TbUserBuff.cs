using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbUserBuff : BaseTable
{
	private readonly Dictionary<int, UserBuff> _dataMap;

	private readonly List<UserBuff> _dataList;

	public Dictionary<int, UserBuff> DataMap => _dataMap;

	public List<UserBuff> DataList => _dataList;

	public UserBuff this[int key] => _dataMap[key];

	public TbUserBuff(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, UserBuff>();
		_dataList = new List<UserBuff>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			UserBuff userBuff = UserBuff.DeserializeUserBuff(_buf);
			_dataList.Add(userBuff);
			_dataMap.Add(userBuff.Id, userBuff);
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

	public UserBuff GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public UserBuff Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (UserBuff data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
