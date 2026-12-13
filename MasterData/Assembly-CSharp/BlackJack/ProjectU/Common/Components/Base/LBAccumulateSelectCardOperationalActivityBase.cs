using System;
using System.Collections.Generic;
using System.Linq;

namespace BlackJack.ProjectU.Common.Components.Base;

public class LBAccumulateSelectCardOperationalActivityBase : LBOperationalActivityBase, ILBAccumulateSelectCardOperationalActivityBase, ILBOperationalActivityBase, IGameEventPipeListener
{
	protected readonly AccumulateSelectCardActivityInfo m_readOnly;

	protected static HashSet<GameEventIdDefine> m_interestEventIds = new HashSet<GameEventIdDefine> { GameEventIdDefine.SelectCard };

	public LBAccumulateSelectCardOperationalActivityBase(AccumulateSelectCardActivityInfo _1, ILBOperationalActivityEnv _1)
		: base(_1, _1)
	{
		m_readOnly = _1;
	}

	public bool _0024Pce()
	{
		bool flag = _0024pAc();
		bool flag2 = _0024sce() == 0 && _0024PAc();
		return flag | flag2;
	}

	public bool _0024qce(int _1, AccumulateSelectCardReceiveRewardType _1, out int _1)
	{
		switch (_1)
		{
		case AccumulateSelectCardReceiveRewardType.PhaseReward:
			return _0024MAc(_1, out _1);
		case AccumulateSelectCardReceiveRewardType.MilestoneReward:
			return _0024nAc(_1, out _1);
		case AccumulateSelectCardReceiveRewardType.MilestoneNodeReward:
			return _0024NAc(_1, out _1);
		default:
			_1 = 15038;
			return false;
		}
	}

	public List<AccumulateSelectCardPhaseInfo> _0024Qce()
	{
		return m_readOnly.PhaseInfos;
	}

	public AccumulateSelectCardPhaseInfo _0024rce(int _1)
	{
		return m_readOnly._0024Ujb(_1);
	}

	public AccumulateSelectCardMilestoneInfo _0024Rce(int _1)
	{
		return m_readOnly._0024vjb(_1);
	}

	public int _0024sce()
	{
		int result = 0;
		if (_0024LCe())
		{
			int num = 0;
			foreach (AccumulateSelectCardPhaseInfo phaseInfo in m_readOnly.PhaseInfos)
			{
				num += phaseInfo.ConfigData.Duration;
				if (!_0024oAc(phaseInfo.PhaseId))
				{
					result = ((m_env._0024oDe() < m_env._0024tde().AddDays(num)) ? phaseInfo.PhaseId : 0);
					break;
				}
			}
		}
		return result;
	}

	public DateTime _0024Sce(int _1)
	{
		DateTime result = m_env._0024tde();
		foreach (AccumulateSelectCardPhaseInfo phaseInfo in m_readOnly.PhaseInfos)
		{
			if (phaseInfo.ConfigData != null)
			{
				result = result.AddDays(phaseInfo.ConfigData.Duration);
			}
			if (phaseInfo.PhaseId == _1)
			{
				break;
			}
		}
		return result;
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024chb()._0024Dhb(GetSupportEventIds());
	}

	public void OnEvent(GameEvent _1)
	{
		if (m_interestEventIds.Contains(_1.m_eventId) && _1.m_eventId == GameEventIdDefine.SelectCard)
		{
			_0024mAc(_1 as EnumableGameEvent);
		}
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return m_interestEventIds.ToList();
	}

	protected void _0024mAc(EnumableGameEvent _1)
	{
		int num = _0024sce();
		if (num == 0)
		{
			return;
		}
		int num2 = _1.m_p3;
		AccumulateSelectCardPhaseInfo accumulateSelectCardPhaseInfo = m_readOnly._0024Ujb(num);
		if (accumulateSelectCardPhaseInfo == null || accumulateSelectCardPhaseInfo.ConfigData == null)
		{
			DebugUtility._0024Pdb("AccumulateSelectCardPhaseInfo ID:{0} data is null", num);
			return;
		}
		do
		{
			int num3 = Math.Min(accumulateSelectCardPhaseInfo.ConfigData.PhaseMaxSelectCardCountGet() - accumulateSelectCardPhaseInfo.PhaseSelectCardCount, num2);
			if (num3 == 0)
			{
				break;
			}
			m_env._0024yde(this, accumulateSelectCardPhaseInfo.PhaseId, num3);
			m_env._0024Yde(this, accumulateSelectCardPhaseInfo.PhaseId, m_env._0024oDe());
			if (_0024oAc(accumulateSelectCardPhaseInfo.PhaseId))
			{
				DebugUtility._0024Odb("LBAccumulateSelectCardOperationalActivityBase::OnSelectCard Phase End at {0}", m_env._0024oDe());
			}
			num2 -= num3;
			int nextPhaseId = accumulateSelectCardPhaseInfo.ConfigData.NextPhaseId;
			if (nextPhaseId == 0)
			{
				break;
			}
			if (num2 > 0)
			{
				accumulateSelectCardPhaseInfo = _0024rce(nextPhaseId);
				if (accumulateSelectCardPhaseInfo == null || accumulateSelectCardPhaseInfo.ConfigData == null)
				{
					DebugUtility._0024Pdb("AccumulateSelectCardPhaseInfo ID:{0} data is null", nextPhaseId);
					break;
				}
			}
		}
		while (num2 > 0);
	}

	protected bool _0024MAc(int _1, out int _1)
	{
		AccumulateSelectCardPhaseInfo accumulateSelectCardPhaseInfo = m_readOnly._0024Ujb(_1);
		if (accumulateSelectCardPhaseInfo == null || accumulateSelectCardPhaseInfo.ConfigData == null)
		{
			_1 = 15036;
			return false;
		}
		if (accumulateSelectCardPhaseInfo.HasClaimedPhaseReward)
		{
			_1 = 15034;
			return false;
		}
		if (!_0024oAc(_1))
		{
			_1 = 15031;
			return false;
		}
		foreach (AccumulateSelectCardMilestoneInfo milestoneInfo in accumulateSelectCardPhaseInfo.MilestoneInfos)
		{
			if (!milestoneInfo.HasClaimedMilestoneReward)
			{
				_1 = 15033;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	protected bool _0024nAc(int _1, out int _1)
	{
		AccumulateSelectCardMilestoneInfo accumulateSelectCardMilestoneInfo = m_readOnly._0024vjb(_1);
		if (accumulateSelectCardMilestoneInfo == null || accumulateSelectCardMilestoneInfo.ConfigData == null)
		{
			_1 = 15037;
			return false;
		}
		if (accumulateSelectCardMilestoneInfo.HasClaimedMilestoneReward)
		{
			_1 = 15034;
			return false;
		}
		if (!_0024OAc(_1))
		{
			_1 = 15031;
			return false;
		}
		if (accumulateSelectCardMilestoneInfo.ClaimedTopRewardIndex < accumulateSelectCardMilestoneInfo.ConfigData.SelectCardRewards.Count - 1)
		{
			_1 = 15032;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected bool _0024NAc(int _1, out int _1)
	{
		AccumulateSelectCardMilestoneInfo accumulateSelectCardMilestoneInfo = m_readOnly._0024vjb(_1);
		if (accumulateSelectCardMilestoneInfo == null || accumulateSelectCardMilestoneInfo.ConfigData == null)
		{
			_1 = 15037;
			return false;
		}
		AccumulateSelectCardPhaseInfo accumulateSelectCardPhaseInfo = m_readOnly._0024Ujb(accumulateSelectCardMilestoneInfo.ConfigData.RelatedPhaseIdGet());
		if (accumulateSelectCardPhaseInfo == null)
		{
			_1 = 15036;
			return false;
		}
		int num = accumulateSelectCardMilestoneInfo.ClaimedTopRewardIndex + 1;
		if (num < accumulateSelectCardMilestoneInfo.ConfigData.SelectCardRewards.Count)
		{
			if (accumulateSelectCardPhaseInfo.PhaseSelectCardCount < accumulateSelectCardMilestoneInfo.ConfigData.SelectCardRewards.get_Item(num).SelectCount)
			{
				_1 = 15035;
				return false;
			}
			_1 = 0;
			return true;
		}
		_1 = 15034;
		return false;
	}

	protected bool _0024oAc(int _1)
	{
		AccumulateSelectCardPhaseInfo accumulateSelectCardPhaseInfo = m_readOnly._0024Ujb(_1);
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

	protected bool _0024OAc(int _1)
	{
		AccumulateSelectCardMilestoneInfo accumulateSelectCardMilestoneInfo = m_readOnly._0024vjb(_1);
		if (accumulateSelectCardMilestoneInfo == null || accumulateSelectCardMilestoneInfo.ConfigData == null)
		{
			return false;
		}
		AccumulateSelectCardPhaseInfo accumulateSelectCardPhaseInfo = m_readOnly._0024Ujb(accumulateSelectCardMilestoneInfo.ConfigData.RelatedPhaseIdGet());
		if (accumulateSelectCardPhaseInfo == null)
		{
			return false;
		}
		return accumulateSelectCardPhaseInfo.PhaseSelectCardCount >= accumulateSelectCardMilestoneInfo.ConfigData.MilestoneMaxSelectCardCountGet();
	}

	protected bool _0024pAc()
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

	protected bool _0024PAc()
	{
		foreach (AccumulateSelectCardPhaseInfo phaseInfo in m_readOnly.PhaseInfos)
		{
			if (phaseInfo.ConfigData == null)
			{
				DebugUtility._0024Pdb("ConfigDataAccumulateSelectCardPhaseInfo ID:{0} is null", phaseInfo.PhaseId);
				return false;
			}
			foreach (AccumulateSelectCardMilestoneInfo milestoneInfo in phaseInfo.MilestoneInfos)
			{
				if (milestoneInfo.ConfigData == null)
				{
					DebugUtility._0024Pdb("ConfigDataAccumulateSelectCardMilestoneInfo ID:{0} is null", milestoneInfo.MilestoneId);
					return false;
				}
				int ;
				if (phaseInfo.PhaseSelectCardCount >= milestoneInfo.ConfigData.MilestoneMaxSelectCardCountGet())
				{
					if (!milestoneInfo.HasClaimedMilestoneReward)
					{
						return false;
					}
				}
				else if (_0024qce(milestoneInfo.MilestoneId, AccumulateSelectCardReceiveRewardType.MilestoneNodeReward, out ))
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
