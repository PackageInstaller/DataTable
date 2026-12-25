using System;
using System.Collections.Generic;
using System.Linq;

namespace BlackJack.ProjectU.Common.Components.Base;

public class LBAccumulateSelectCardOperationalActivityBase : LBOperationalActivityBase, ILBAccumulateSelectCardOperationalActivityBase, ILBOperationalActivityBase, IGameEventPipeListener
{
	protected readonly AccumulateSelectCardActivityInfo m_readOnly;

	protected static HashSet<GameEventIdDefine> m_interestEventIds = new HashSet<GameEventIdDefine> { GameEventIdDefine.SelectCard };

	public LBAccumulateSelectCardOperationalActivityBase(AccumulateSelectCardActivityInfo p1, ILBOperationalActivityEnv p2)
		: base(p1, p2)
	{
		m_readOnly = p1;
	}

	public bool _0024QJe()
	{
		bool flag = _0024Cec();
		bool flag2 = _0024tJe() == 0 && _0024dec();
		return flag | flag2;
	}

	public bool _0024rJe(int p1, AccumulateSelectCardReceiveRewardType p2, out int p3)
	{
		switch (p2)
		{
		case AccumulateSelectCardReceiveRewardType.PhaseReward:
			return _0024aec(p1, out p3);
		case AccumulateSelectCardReceiveRewardType.MilestoneReward:
			return _0024Aec(p1, out p3);
		case AccumulateSelectCardReceiveRewardType.MilestoneNodeReward:
			return _0024bec(p1, out p3);
		default:
			p3 = 15038;
			return false;
		}
	}

	public List<AccumulateSelectCardPhaseInfo> _0024RJe()
	{
		return m_readOnly.PhaseInfos;
	}

	public AccumulateSelectCardPhaseInfo _0024sJe(int p1)
	{
		return m_readOnly._0024ekb(p1);
	}

	public AccumulateSelectCardMilestoneInfo _0024SJe(int p1)
	{
		return m_readOnly._0024Ekb(p1);
	}

	public int _0024tJe()
	{
		int result = 0;
		if (_0024Mke())
		{
			int num = 0;
			foreach (AccumulateSelectCardPhaseInfo phaseInfo in m_readOnly.PhaseInfos)
			{
				num += phaseInfo.ConfigData.Duration;
				if (!_0024Bec(phaseInfo.PhaseId))
				{
					result = ((m_env._0024ple() < m_env._0024uKe().AddDays(num)) ? phaseInfo.PhaseId : 0);
					break;
				}
			}
		}
		return result;
	}

	public DateTime _0024TJe(int p1)
	{
		DateTime result = m_env._0024uKe();
		foreach (AccumulateSelectCardPhaseInfo phaseInfo in m_readOnly.PhaseInfos)
		{
			if (phaseInfo.ConfigData != null)
			{
				result = result.AddDays(phaseInfo.ConfigData.Duration);
			}
			if (phaseInfo.PhaseId == p1)
			{
				break;
			}
		}
		return result;
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024KHb()._0024mHb(GetSupportEventIds());
	}

	public void OnEvent(GameEvent p1)
	{
		if (m_interestEventIds.Contains(p1.m_eventId) && p1.m_eventId == GameEventIdDefine.SelectCard)
		{
			_0024ZDc(p1 as EnumableGameEvent);
		}
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return m_interestEventIds.ToList();
	}

	protected void _0024ZDc(EnumableGameEvent p1)
	{
		int num = _0024tJe();
		if (num == 0)
		{
			return;
		}
		int num2 = p1.m_p3;
		AccumulateSelectCardPhaseInfo accumulateSelectCardPhaseInfo = m_readOnly._0024ekb(num);
		if (accumulateSelectCardPhaseInfo == null || accumulateSelectCardPhaseInfo.ConfigData == null)
		{
			DebugUtility._0024WDb("AccumulateSelectCardPhaseInfo ID:{0} data is null", num);
			return;
		}
		do
		{
			int num3 = Math.Min(accumulateSelectCardPhaseInfo.ConfigData.PhaseMaxSelectCardCountGet() - accumulateSelectCardPhaseInfo.PhaseSelectCardCount, num2);
			if (num3 == 0)
			{
				break;
			}
			m_env._0024zKe(this, accumulateSelectCardPhaseInfo.PhaseId, num3);
			m_env._0024ZKe(this, accumulateSelectCardPhaseInfo.PhaseId, m_env._0024ple());
			if (_0024Bec(accumulateSelectCardPhaseInfo.PhaseId))
			{
				DebugUtility._0024VDb("LBAccumulateSelectCardOperationalActivityBase::OnSelectCard Phase End at {0}", m_env._0024ple());
			}
			num2 -= num3;
			int nextPhaseId = accumulateSelectCardPhaseInfo.ConfigData.NextPhaseId;
			if (nextPhaseId == 0)
			{
				break;
			}
			if (num2 > 0)
			{
				accumulateSelectCardPhaseInfo = _0024sJe(nextPhaseId);
				if (accumulateSelectCardPhaseInfo == null || accumulateSelectCardPhaseInfo.ConfigData == null)
				{
					DebugUtility._0024WDb("AccumulateSelectCardPhaseInfo ID:{0} data is null", nextPhaseId);
					break;
				}
			}
		}
		while (num2 > 0);
	}

	protected bool _0024aec(int p1, out int p2)
	{
		AccumulateSelectCardPhaseInfo accumulateSelectCardPhaseInfo = m_readOnly._0024ekb(p1);
		if (accumulateSelectCardPhaseInfo == null || accumulateSelectCardPhaseInfo.ConfigData == null)
		{
			p2 = 15036;
			return false;
		}
		if (accumulateSelectCardPhaseInfo.HasClaimedPhaseReward)
		{
			p2 = 15034;
			return false;
		}
		if (!_0024Bec(p1))
		{
			p2 = 15031;
			return false;
		}
		foreach (AccumulateSelectCardMilestoneInfo milestoneInfo in accumulateSelectCardPhaseInfo.MilestoneInfos)
		{
			if (!milestoneInfo.HasClaimedMilestoneReward)
			{
				p2 = 15033;
				return false;
			}
		}
		p2 = 0;
		return true;
	}

	protected bool _0024Aec(int p1, out int p2)
	{
		AccumulateSelectCardMilestoneInfo accumulateSelectCardMilestoneInfo = m_readOnly._0024Ekb(p1);
		if (accumulateSelectCardMilestoneInfo == null || accumulateSelectCardMilestoneInfo.ConfigData == null)
		{
			p2 = 15037;
			return false;
		}
		if (accumulateSelectCardMilestoneInfo.HasClaimedMilestoneReward)
		{
			p2 = 15034;
			return false;
		}
		if (!_0024cec(p1))
		{
			p2 = 15031;
			return false;
		}
		if (accumulateSelectCardMilestoneInfo.ClaimedTopRewardIndex < accumulateSelectCardMilestoneInfo.ConfigData.SelectCardRewards.Count - 1)
		{
			p2 = 15032;
			return false;
		}
		p2 = 0;
		return true;
	}

	protected bool _0024bec(int p1, out int p2)
	{
		AccumulateSelectCardMilestoneInfo accumulateSelectCardMilestoneInfo = m_readOnly._0024Ekb(p1);
		if (accumulateSelectCardMilestoneInfo == null || accumulateSelectCardMilestoneInfo.ConfigData == null)
		{
			p2 = 15037;
			return false;
		}
		AccumulateSelectCardPhaseInfo accumulateSelectCardPhaseInfo = m_readOnly._0024ekb(accumulateSelectCardMilestoneInfo.ConfigData.RelatedPhaseIdGet());
		if (accumulateSelectCardPhaseInfo == null)
		{
			p2 = 15036;
			return false;
		}
		int num = accumulateSelectCardMilestoneInfo.ClaimedTopRewardIndex + 1;
		if (num < accumulateSelectCardMilestoneInfo.ConfigData.SelectCardRewards.Count)
		{
			if (accumulateSelectCardPhaseInfo.PhaseSelectCardCount < accumulateSelectCardMilestoneInfo.ConfigData.SelectCardRewards.get_Item(num).SelectCount)
			{
				p2 = 15035;
				return false;
			}
			p2 = 0;
			return true;
		}
		p2 = 15034;
		return false;
	}

	protected bool _0024Bec(int p1)
	{
		AccumulateSelectCardPhaseInfo accumulateSelectCardPhaseInfo = m_readOnly._0024ekb(p1);
		if (accumulateSelectCardPhaseInfo == null || accumulateSelectCardPhaseInfo.ConfigData == null)
		{
			return false;
		}
		int num = accumulateSelectCardPhaseInfo.ConfigData.PhaseMaxSelectCardCountGet();
		if (accumulateSelectCardPhaseInfo.PhaseSelectCardCount >= num)
		{
			return true;
		}
		return false;
	}

	protected bool _0024cec(int p1)
	{
		AccumulateSelectCardMilestoneInfo accumulateSelectCardMilestoneInfo = m_readOnly._0024Ekb(p1);
		if (accumulateSelectCardMilestoneInfo == null || accumulateSelectCardMilestoneInfo.ConfigData == null)
		{
			return false;
		}
		AccumulateSelectCardPhaseInfo accumulateSelectCardPhaseInfo = m_readOnly._0024ekb(accumulateSelectCardMilestoneInfo.ConfigData.RelatedPhaseIdGet());
		if (accumulateSelectCardPhaseInfo == null)
		{
			return false;
		}
		return accumulateSelectCardPhaseInfo.PhaseSelectCardCount >= accumulateSelectCardMilestoneInfo.ConfigData.MilestoneMaxSelectCardCountGet();
	}

	protected bool _0024Cec()
	{
		foreach (AccumulateSelectCardPhaseInfo phaseInfo in m_readOnly.PhaseInfos)
		{
			if (!phaseInfo.HasClaimedPhaseReward)
			{
				return false;
			}
		}
		return true;
	}

	protected bool _0024dec()
	{
		foreach (AccumulateSelectCardPhaseInfo phaseInfo in m_readOnly.PhaseInfos)
		{
			if (phaseInfo.ConfigData == null)
			{
				DebugUtility._0024WDb("ConfigDataAccumulateSelectCardPhaseInfo ID:{0} is null", phaseInfo.PhaseId);
				return false;
			}
			foreach (AccumulateSelectCardMilestoneInfo milestoneInfo in phaseInfo.MilestoneInfos)
			{
				if (milestoneInfo.ConfigData == null)
				{
					DebugUtility._0024WDb("ConfigDataAccumulateSelectCardMilestoneInfo ID:{0} is null", milestoneInfo.MilestoneId);
					return false;
				}
				int p;
				if (phaseInfo.PhaseSelectCardCount >= milestoneInfo.ConfigData.MilestoneMaxSelectCardCountGet())
				{
					if (!milestoneInfo.HasClaimedMilestoneReward)
					{
						return false;
					}
				}
				else if (_0024rJe(milestoneInfo.MilestoneId, AccumulateSelectCardReceiveRewardType.MilestoneNodeReward, out p))
				{
					return false;
				}
			}
			if (phaseInfo.PhaseSelectCardCount >= phaseInfo.ConfigData.PhaseMaxSelectCardCountGet() && !phaseInfo.HasClaimedPhaseReward)
			{
				return false;
			}
		}
		return true;
	}
}
