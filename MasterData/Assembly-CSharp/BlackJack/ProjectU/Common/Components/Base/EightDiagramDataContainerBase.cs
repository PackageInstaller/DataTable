using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class EightDiagramDataContainerBase : IEightDiagramDataContainerBase
{
	private EightDiagramDataSectionBase _0024bpb;

	public virtual void _0024IZd(EightDiagramDataSectionBase _1)
	{
		_0024bpb = _1;
	}

	public void _0024kre()
	{
		_0024bpb._0024Zqc();
	}

	public void _0024Kre(int _1, int _1, bool _1)
	{
		if (!_0024bpb.m_fightRecords.TryGetValue(_1, out var value))
		{
			value = new EightDiagramFightRecord
			{
				LevelId = _1
			};
			_0024bpb.m_fightRecords.Add(_1, value);
		}
		value.UsedAssistId = _1;
		if (!_0024bpb.m_rewardInfos.TryGetValue(_1, out var value2))
		{
			value2 = new EightDiagramRewardInfo
			{
				LevelId = _1
			};
			_0024bpb.m_rewardInfos.Add(_1, value2);
		}
		value2.GotNormalReward = true;
		if (_1)
		{
			value2.GotHardReward = true;
		}
		_0024bpb._0024scd();
	}

	public bool _0024lre(int _1)
	{
		return _0024bpb.m_fightRecords.ContainsKey(_1);
	}

	public bool _0024Lre(int _1, int _1)
	{
		foreach (EightDiagramFightRecord value in _0024bpb.m_fightRecords.Values)
		{
			if (value.LevelId != _1 && value.UsedAssistId == _1)
			{
				return true;
			}
		}
		return false;
	}

	public IEnumerable<int> _0024mre(int _1)
	{
		foreach (EightDiagramFightRecord value in _0024bpb.m_fightRecords.Values)
		{
			if (value.LevelId != _1)
			{
				yield return value.UsedAssistId;
			}
		}
	}

	public void _0024Mre(int _1)
	{
		if (_0024bpb.m_fightRecords.Remove(_1))
		{
			_0024bpb._0024scd();
		}
	}

	public bool _0024nre(int _1, bool _1)
	{
		if (!_0024bpb.m_rewardInfos.TryGetValue(_1, out var value))
		{
			return false;
		}
		if (!_1)
		{
			return value.GotNormalReward;
		}
		return value.GotHardReward;
	}
}
