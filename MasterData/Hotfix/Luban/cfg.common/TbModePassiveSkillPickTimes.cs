using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbModePassiveSkillPickTimes : BaseTable
{
	private readonly List<ModePassiveSkillPickTimes> _dataList;

	private Dictionary<(int, int), ModePassiveSkillPickTimes> _dataMapUnion;

	public List<ModePassiveSkillPickTimes> DataList => _dataList;

	public TbModePassiveSkillPickTimes(ByteBuf _buf)
	{
		_dataList = new List<ModePassiveSkillPickTimes>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			ModePassiveSkillPickTimes item = ModePassiveSkillPickTimes.DeserializeModePassiveSkillPickTimes(_buf);
			_dataList.Add(item);
		}
		_dataMapUnion = new Dictionary<(int, int), ModePassiveSkillPickTimes>();
		foreach (ModePassiveSkillPickTimes data in _dataList)
		{
			_dataMapUnion.Add((data.BDModeID, data.TriggerSeq), data);
		}
	}

	public ModePassiveSkillPickTimes Get(int BDModeID, int TriggerSeq)
	{
		if (!_dataMapUnion.TryGetValue((BDModeID, TriggerSeq), out var value))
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
		foreach (ModePassiveSkillPickTimes data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
