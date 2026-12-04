using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbModePassiveSkillSlotUnlock : BaseTable
{
	private readonly List<ModePassiveSkillSlotUnlock> _dataList;

	private Dictionary<(int, int), ModePassiveSkillSlotUnlock> _dataMapUnion;

	public List<ModePassiveSkillSlotUnlock> DataList => _dataList;

	public TbModePassiveSkillSlotUnlock(ByteBuf _buf)
	{
		_dataList = new List<ModePassiveSkillSlotUnlock>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			ModePassiveSkillSlotUnlock item = ModePassiveSkillSlotUnlock.DeserializeModePassiveSkillSlotUnlock(_buf);
			_dataList.Add(item);
		}
		_dataMapUnion = new Dictionary<(int, int), ModePassiveSkillSlotUnlock>();
		foreach (ModePassiveSkillSlotUnlock data in _dataList)
		{
			_dataMapUnion.Add((data.BDModeID, data.UnlockSlotID), data);
		}
	}

	public ModePassiveSkillSlotUnlock Get(int BDModeID, int UnlockSlotID)
	{
		if (!_dataMapUnion.TryGetValue((BDModeID, UnlockSlotID), out var value))
		{
			return null;
		}
		return value;
	}

	public void Release()
	{
		if (_dataList != null)
		{
			_dataList.Clear();
		}
	}

	public void ResolveRef(Tables tables)
	{
		foreach (ModePassiveSkillSlotUnlock data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
