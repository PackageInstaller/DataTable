using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbModePassiveSkillGroupGradePick : BaseTable
{
	private readonly Dictionary<int, ModePassiveSkillGroupGradePick> _dataMap;

	private readonly List<ModePassiveSkillGroupGradePick> _dataList;

	public Dictionary<int, ModePassiveSkillGroupGradePick> DataMap => _dataMap;

	public List<ModePassiveSkillGroupGradePick> DataList => _dataList;

	public ModePassiveSkillGroupGradePick this[int key] => _dataMap[key];

	public TbModePassiveSkillGroupGradePick(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, ModePassiveSkillGroupGradePick>();
		_dataList = new List<ModePassiveSkillGroupGradePick>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			ModePassiveSkillGroupGradePick modePassiveSkillGroupGradePick = ModePassiveSkillGroupGradePick.DeserializeModePassiveSkillGroupGradePick(_buf);
			_dataList.Add(modePassiveSkillGroupGradePick);
			_dataMap.Add(modePassiveSkillGroupGradePick.ID, modePassiveSkillGroupGradePick);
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

	public ModePassiveSkillGroupGradePick GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public ModePassiveSkillGroupGradePick Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (ModePassiveSkillGroupGradePick data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
