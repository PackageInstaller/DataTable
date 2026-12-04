using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbPassiveSkillGrouping : BaseTable
{
	private readonly Dictionary<int, PassiveSkillGrouping> _dataMap;

	private readonly List<PassiveSkillGrouping> _dataList;

	public Dictionary<int, PassiveSkillGrouping> DataMap => _dataMap;

	public List<PassiveSkillGrouping> DataList => _dataList;

	public PassiveSkillGrouping this[int key] => _dataMap[key];

	public TbPassiveSkillGrouping(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, PassiveSkillGrouping>();
		_dataList = new List<PassiveSkillGrouping>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			PassiveSkillGrouping passiveSkillGrouping = PassiveSkillGrouping.DeserializePassiveSkillGrouping(_buf);
			_dataList.Add(passiveSkillGrouping);
			_dataMap.Add(passiveSkillGrouping.BDGroupID, passiveSkillGrouping);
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

	public PassiveSkillGrouping GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public PassiveSkillGrouping Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (PassiveSkillGrouping data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
