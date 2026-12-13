using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SecretsDailyCopyDataContainerBase : ISecretsDailyCopyDataContainerBase
{
	protected SecretsDailyCopyDataSectionBase m_dsBase;

	public virtual void _0024HYe(SecretsDailyCopyDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public bool _0024AYe(SecretsCopyType _1, int _1)
	{
		return _0024EYe(_1).m_completedSections.Contains(_1);
	}

	public void _0024bYe(SecretsCopyType _1, int _1)
	{
		SecretsDailyCopyInfo secretsDailyCopyInfo = _0024EYe(_1);
		if (!secretsDailyCopyInfo.m_completedSections.Contains(_1))
		{
			secretsDailyCopyInfo.m_completedSections.Add(_1);
			m_dsBase._0024scd();
		}
	}

	public int _0024BYe()
	{
		return m_dsBase.m_dailySweepTimes;
	}

	public void _0024cYe(int _1)
	{
		if (m_dsBase.m_dailySweepTimes != _1)
		{
			m_dsBase.m_dailySweepTimes = _1;
			m_dsBase._0024scd();
		}
	}

	public int _0024CYe(SecretsCopyType _1)
	{
		return _0024EYe(_1).m_dailyRewardTimes;
	}

	public void _0024dYe(SecretsCopyType _1, int _1)
	{
		SecretsDailyCopyInfo secretsDailyCopyInfo = _0024EYe(_1);
		if (secretsDailyCopyInfo.m_dailyRewardTimes != _1)
		{
			secretsDailyCopyInfo.m_dailyRewardTimes = _1;
			m_dsBase._0024scd();
		}
	}

	public int _0024DYe(SecretsCopyType _1)
	{
		return _0024EYe(_1).m_dailyChallengeTimes;
	}

	public void _0024eYe(SecretsCopyType _1, int _1)
	{
		SecretsDailyCopyInfo secretsDailyCopyInfo = _0024EYe(_1);
		if (secretsDailyCopyInfo.m_dailyChallengeTimes != _1)
		{
			secretsDailyCopyInfo.m_dailyChallengeTimes = _1;
			m_dsBase._0024scd();
		}
	}

	public SecretsDailyCopyInfo _0024EYe(SecretsCopyType _1)
	{
		if (!m_dsBase.m_dailyCopyInfos.TryGetValue(_1, out var value))
		{
			value = new SecretsDailyCopyInfo
			{
				m_copyType = _1
			};
			if (_1 == SecretsCopyType.SecretsCopyType_ArrestWarrant)
			{
				value.m_arrestWarrantInfo = new ArrestWarrantInfo();
			}
			m_dsBase.m_dailyCopyInfos.Add(_1, value);
			m_dsBase._0024scd();
		}
		return value;
	}

	public int _0024fYe(SecretsCopyType _1)
	{
		return _0024EYe(_1).m_dailyRewardTimesNeverExpires;
	}

	public void _0024FYe(SecretsCopyType _1, int _1)
	{
		SecretsDailyCopyInfo secretsDailyCopyInfo = _0024EYe(_1);
		if (secretsDailyCopyInfo.m_dailyRewardTimesNeverExpires + _1 >= 0)
		{
			secretsDailyCopyInfo.m_dailyRewardTimesNeverExpires += _1;
			m_dsBase._0024scd();
		}
	}

	public IEnumerable<SecretsDailyCopyInfo> _0024gYe()
	{
		return m_dsBase.m_dailyCopyInfos.Values;
	}

	public int _0024GYe(int _1)
	{
		SecretsDailyCopyInfo secretsDailyCopyInfo = _0024EYe(SecretsCopyType.SecretsCopyType_ArrestWarrant);
		if (secretsDailyCopyInfo.m_arrestWarrantInfo == null)
		{
			secretsDailyCopyInfo.m_arrestWarrantInfo = new ArrestWarrantInfo();
			m_dsBase._0024scd();
		}
		secretsDailyCopyInfo.m_arrestWarrantInfo.m_historyGoldNums.TryGetValue(_1, out var value);
		return value;
	}

	public void _0024hYe(int _1, int _1)
	{
		SecretsDailyCopyInfo secretsDailyCopyInfo = _0024EYe(SecretsCopyType.SecretsCopyType_ArrestWarrant);
		if (secretsDailyCopyInfo.m_arrestWarrantInfo == null)
		{
			secretsDailyCopyInfo.m_arrestWarrantInfo = new ArrestWarrantInfo();
		}
		secretsDailyCopyInfo.m_arrestWarrantInfo.m_historyGoldNums.set_Item(_1, _1);
		m_dsBase._0024scd();
	}
}
