using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbModePassiveSkillThrow : BaseTable
{
	private readonly Dictionary<int, ModePassiveSkillThrow> _dataMap;

	private readonly List<ModePassiveSkillThrow> _dataList;

	public Dictionary<int, ModePassiveSkillThrow> DataMap => _dataMap;

	public List<ModePassiveSkillThrow> DataList => _dataList;

	public ModePassiveSkillThrow this[int key] => _dataMap[key];

	public TbModePassiveSkillThrow(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, ModePassiveSkillThrow>();
		_dataList = new List<ModePassiveSkillThrow>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			ModePassiveSkillThrow modePassiveSkillThrow = ModePassiveSkillThrow.DeserializeModePassiveSkillThrow(_buf);
			_dataList.Add(modePassiveSkillThrow);
			_dataMap.Add(modePassiveSkillThrow.ID, modePassiveSkillThrow);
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

	public ModePassiveSkillThrow GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public ModePassiveSkillThrow Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (ModePassiveSkillThrow data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
