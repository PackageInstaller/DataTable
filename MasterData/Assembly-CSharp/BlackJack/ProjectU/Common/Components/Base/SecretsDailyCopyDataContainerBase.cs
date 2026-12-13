using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SecretsDailyCopyDataContainerBase : ISecretsDailyCopyDataContainerBase
{
	protected SecretsDailyCopyDataSectionBase m_dsBase;

	public virtual void _0024qfE(SecretsDailyCopyDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public bool _0024jfE(SecretsCopyType _1, int _1)
	{
		return _0024nfE(_1).m_completedSections.Contains(_1);
	}

	public void _0024JfE(SecretsCopyType _1, int _1)
	{
		SecretsDailyCopyInfo secretsDailyCopyInfo = _0024nfE(_1);
		if (!secretsDailyCopyInfo.m_completedSections.Contains(_1))
		{
			secretsDailyCopyInfo.m_completedSections.Add(_1);
			m_dsBase._0024uGd();
		}
	}

	public int _0024kfE()
	{
		return m_dsBase.m_dailySweepTimes;
	}

	public void _0024KfE(int _1)
	{
		if (m_dsBase.m_dailySweepTimes != _1)
		{
			m_dsBase.m_dailySweepTimes = _1;
			m_dsBase._0024uGd();
		}
	}

	public int _0024lfE(SecretsCopyType _1)
	{
		return _0024nfE(_1).m_dailyRewardTimes;
	}

	public void _0024LfE(SecretsCopyType _1, int _1)
	{
		SecretsDailyCopyInfo secretsDailyCopyInfo = _0024nfE(_1);
		if (secretsDailyCopyInfo.m_dailyRewardTimes != _1)
		{
			secretsDailyCopyInfo.m_dailyRewardTimes = _1;
			m_dsBase._0024uGd();
		}
	}

	public int _0024mfE(SecretsCopyType _1)
	{
		return _0024nfE(_1).m_dailyChallengeTimes;
	}

	public void _0024MfE(SecretsCopyType _1, int _1)
	{
		SecretsDailyCopyInfo secretsDailyCopyInfo = _0024nfE(_1);
		if (secretsDailyCopyInfo.m_dailyChallengeTimes != _1)
		{
			secretsDailyCopyInfo.m_dailyChallengeTimes = _1;
			m_dsBase._0024uGd();
		}
	}

	public SecretsDailyCopyInfo _0024nfE(SecretsCopyType _1)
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
			m_dsBase._0024uGd();
		}
		return value;
	}

	public int _0024NfE(SecretsCopyType _1)
	{
		return _0024nfE(_1).m_dailyRewardTimesNeverExpires;
	}

	public void _0024ofE(SecretsCopyType _1, int _1)
	{
		SecretsDailyCopyInfo secretsDailyCopyInfo = _0024nfE(_1);
		if (secretsDailyCopyInfo.m_dailyRewardTimesNeverExpires + _1 >= 0)
		{
			secretsDailyCopyInfo.m_dailyRewardTimesNeverExpires += _1;
			m_dsBase._0024uGd();
		}
	}

	public IEnumerable<SecretsDailyCopyInfo> _0024OfE()
	{
		return m_dsBase.m_dailyCopyInfos.Values;
	}

	public int _0024pfE(int _1)
	{
		SecretsDailyCopyInfo secretsDailyCopyInfo = _0024nfE(SecretsCopyType.SecretsCopyType_ArrestWarrant);
		if (secretsDailyCopyInfo.m_arrestWarrantInfo == null)
		{
			secretsDailyCopyInfo.m_arrestWarrantInfo = new ArrestWarrantInfo();
			m_dsBase._0024uGd();
		}
		secretsDailyCopyInfo.m_arrestWarrantInfo.m_historyGoldNums.TryGetValue(_1, out var value);
		return value;
	}

	public void _0024PfE(int _1, int _1)
	{
		SecretsDailyCopyInfo secretsDailyCopyInfo = _0024nfE(SecretsCopyType.SecretsCopyType_ArrestWarrant);
		if (secretsDailyCopyInfo.m_arrestWarrantInfo == null)
		{
			secretsDailyCopyInfo.m_arrestWarrantInfo = new ArrestWarrantInfo();
		}
		secretsDailyCopyInfo.m_arrestWarrantInfo.m_historyGoldNums.set_Item(_1, _1);
		m_dsBase._0024uGd();
	}
}
