using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbAccountSkillPassive : BaseTable
{
	private readonly Dictionary<int, AccountSkillPassive> _dataMap;

	private readonly List<AccountSkillPassive> _dataList;

	public Dictionary<int, AccountSkillPassive> DataMap => _dataMap;

	public List<AccountSkillPassive> DataList => _dataList;

	public AccountSkillPassive this[int key] => _dataMap[key];

	public TbAccountSkillPassive(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, AccountSkillPassive>();
		_dataList = new List<AccountSkillPassive>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			AccountSkillPassive accountSkillPassive = AccountSkillPassive.DeserializeAccountSkillPassive(_buf);
			_dataList.Add(accountSkillPassive);
			_dataMap.Add(accountSkillPassive.BDGroupID, accountSkillPassive);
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

	public AccountSkillPassive GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public AccountSkillPassive Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (AccountSkillPassive data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
