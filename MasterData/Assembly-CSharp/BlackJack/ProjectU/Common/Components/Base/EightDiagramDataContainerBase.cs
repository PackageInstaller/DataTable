using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class EightDiagramDataContainerBase : IEightDiagramDataContainerBase
{
	private EightDiagramDataSectionBase _0024XRb;

	public virtual void _0024gED(EightDiagramDataSectionBase _1)
	{
		_0024XRb = _1;
	}

	public void _0024eXe()
	{
		_0024XRb._0024UUc();
	}

	public void _0024EXe(int _1, int _1, bool _1)
	{
		if (!_0024XRb.m_fightRecords.TryGetValue(_1, out var value))
		{
			value = new EightDiagramFightRecord
			{
				LevelId = _1
			};
			_0024XRb.m_fightRecords.Add(_1, value);
		}
		value.UsedAssistId = _1;
		if (!_0024XRb.m_rewardInfos.TryGetValue(_1, out var value2))
		{
			value2 = new EightDiagramRewardInfo
			{
				LevelId = _1
			};
			_0024XRb.m_rewardInfos.Add(_1, value2);
		}
		value2.GotNormalReward = true;
		if (_1)
		{
			value2.GotHardReward = true;
		}
		_0024XRb._0024uGd();
	}

	public bool _0024fXe(int _1)
	{
		return _0024XRb.m_fightRecords.ContainsKey(_1);
	}

	public bool _0024FXe(int _1, int _1)
	{
		foreach (EightDiagramFightRecord value in _0024XRb.m_fightRecords.Values)
		{
			if (value.LevelId != _1 && value.UsedAssistId == _1)
			{
				return true;
			}
		}
		return false;
	}

	public IEnumerable<int> _0024gXe(int _1)
	{
		foreach (EightDiagramFightRecord value in _0024XRb.m_fightRecords.Values)
		{
			if (value.LevelId != _1)
			{
				yield return value.UsedAssistId;
			}
		}
	}

	public void _0024GXe(int _1)
	{
		if (_0024XRb.m_fightRecords.Remove(_1))
		{
			_0024XRb._0024uGd();
		}
	}

	public bool _0024hXe(int _1, bool _1)
	{
		if (!_0024XRb.m_rewardInfos.TryGetValue(_1, out var value))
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
