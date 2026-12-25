using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SecretsDailyCopyDataContainerBase : ISecretsDailyCopyDataContainerBase
{
	protected SecretsDailyCopyDataSectionBase m_dsBase;

	public virtual void _0024GGE(SecretsDailyCopyDataSectionBase p1)
	{
		m_dsBase = p1;
	}

	public bool _0024ZgE(SecretsCopyType p1, int p2)
	{
		return _0024DGE(p1).m_completedSections.Contains(p2);
	}

	public void _0024aGE(SecretsCopyType p1, int p2)
	{
		SecretsDailyCopyInfo secretsDailyCopyInfo = _0024DGE(p1);
		if (!secretsDailyCopyInfo.m_completedSections.Contains(p2))
		{
			secretsDailyCopyInfo.m_completedSections.Add(p2);
			m_dsBase._0024wHd();
		}
	}

	public int _0024AGE()
	{
		return m_dsBase.m_dailySweepTimes;
	}

	public void _0024bGE(int p1)
	{
		if (m_dsBase.m_dailySweepTimes != p1)
		{
			m_dsBase.m_dailySweepTimes = p1;
			m_dsBase._0024wHd();
		}
	}

	public int _0024BGE(SecretsCopyType p1)
	{
		return _0024DGE(p1).m_dailyRewardTimes;
	}

	public void _0024cGE(SecretsCopyType p1, int p2)
	{
		SecretsDailyCopyInfo secretsDailyCopyInfo = _0024DGE(p1);
		if (secretsDailyCopyInfo.m_dailyRewardTimes != p2)
		{
			secretsDailyCopyInfo.m_dailyRewardTimes = p2;
			m_dsBase._0024wHd();
		}
	}

	public int _0024CGE(SecretsCopyType p1)
	{
		return _0024DGE(p1).m_dailyChallengeTimes;
	}

	public void _0024dGE(SecretsCopyType p1, int p2)
	{
		SecretsDailyCopyInfo secretsDailyCopyInfo = _0024DGE(p1);
		if (secretsDailyCopyInfo.m_dailyChallengeTimes != p2)
		{
			secretsDailyCopyInfo.m_dailyChallengeTimes = p2;
			m_dsBase._0024wHd();
		}
	}

	public SecretsDailyCopyInfo _0024DGE(SecretsCopyType p1)
	{
		if (!m_dsBase.m_dailyCopyInfos.TryGetValue(p1, out var value))
		{
			value = new SecretsDailyCopyInfo
			{
				m_copyType = p1
			};
			if (p1 == SecretsCopyType.SecretsCopyType_ArrestWarrant)
			{
				value.m_arrestWarrantInfo = new ArrestWarrantInfo();
			}
			m_dsBase.m_dailyCopyInfos.Add(p1, value);
			m_dsBase._0024wHd();
		}
		return value;
	}

	public int _0024eGE(SecretsCopyType p1)
	{
		return _0024DGE(p1).m_dailyRewardTimesNeverExpires;
	}

	public void _0024EGE(SecretsCopyType p1, int p2)
	{
		SecretsDailyCopyInfo secretsDailyCopyInfo = _0024DGE(p1);
		if (secretsDailyCopyInfo.m_dailyRewardTimesNeverExpires + p2 >= 0)
		{
			secretsDailyCopyInfo.m_dailyRewardTimesNeverExpires += p2;
			m_dsBase._0024wHd();
		}
	}

	public IEnumerable<SecretsDailyCopyInfo> _0024fGE()
	{
		return m_dsBase.m_dailyCopyInfos.Values;
	}

	public int _0024FGE(int p1)
	{
		SecretsDailyCopyInfo secretsDailyCopyInfo = _0024DGE(SecretsCopyType.SecretsCopyType_ArrestWarrant);
		if (secretsDailyCopyInfo.m_arrestWarrantInfo == null)
		{
			secretsDailyCopyInfo.m_arrestWarrantInfo = new ArrestWarrantInfo();
			m_dsBase._0024wHd();
		}
		secretsDailyCopyInfo.m_arrestWarrantInfo.m_historyGoldNums.TryGetValue(p1, out var value);
		return value;
	}

	public void _0024gGE(int p1, int p2)
	{
		SecretsDailyCopyInfo secretsDailyCopyInfo = _0024DGE(SecretsCopyType.SecretsCopyType_ArrestWarrant);
		if (secretsDailyCopyInfo.m_arrestWarrantInfo == null)
		{
			secretsDailyCopyInfo.m_arrestWarrantInfo = new ArrestWarrantInfo();
		}
		secretsDailyCopyInfo.m_arrestWarrantInfo.m_historyGoldNums.set_Item(p1, p2);
		m_dsBase._0024wHd();
	}
}
