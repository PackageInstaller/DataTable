using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;

namespace BlackJack.ProjectU.Common;

public class BattleCompTeamVote : BattleCompBase, IBattleCompTeamVote, IBattleCompBase, IBattleTeamVote
{
	[CompilerGenerated]
	private Action<ControllerId> _0024WW;

	[CompilerGenerated]
	private Action<ControllerId, TeamVoteStatus> _0024xW;

	[CompilerGenerated]
	private Action<bool, TeamQuitVoteInfo> _0024XW;

	[CompilerGenerated]
	private Action<TeamQuitVoteInfo> _0024yW;

	protected TeamQuitVoteInfo m_quitVoteInfo;

	protected readonly uint m_voteTimeout;

	protected readonly uint m_teamVoteCD;

	private readonly IBattleBaseEnv _0024YW;

	private uint _0024zW;

	protected IBattleCompFormationSetupBase m_battleCompFormationSetupBase;

	protected IBattleCompController m_battleCompController;

	protected IBattleCompReferee m_battleCompReferee;

	public event Action<ControllerId> EventOnStartTeamQuitVote
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId> action = _0024WW;
			Action<ControllerId> action2;
			do
			{
				action2 = action;
				Action<ControllerId> value2 = (Action<ControllerId>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024WW, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId> action = _0024WW;
			Action<ControllerId> action2;
			do
			{
				action2 = action;
				Action<ControllerId> value2 = (Action<ControllerId>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024WW, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, TeamVoteStatus> EventOnJoinTeamQuitVote
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, TeamVoteStatus> action = _0024xW;
			Action<ControllerId, TeamVoteStatus> action2;
			do
			{
				action2 = action;
				Action<ControllerId, TeamVoteStatus> value2 = (Action<ControllerId, TeamVoteStatus>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024xW, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, TeamVoteStatus> action = _0024xW;
			Action<ControllerId, TeamVoteStatus> action2;
			do
			{
				action2 = action;
				Action<ControllerId, TeamVoteStatus> value2 = (Action<ControllerId, TeamVoteStatus>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024xW, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<bool, TeamQuitVoteInfo> EventOnNotifyTeamQuitVoteResult
	{
		[CompilerGenerated]
		add
		{
			Action<bool, TeamQuitVoteInfo> action = _0024XW;
			Action<bool, TeamQuitVoteInfo> action2;
			do
			{
				action2 = action;
				Action<bool, TeamQuitVoteInfo> value2 = (Action<bool, TeamQuitVoteInfo>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024XW, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<bool, TeamQuitVoteInfo> action = _0024XW;
			Action<bool, TeamQuitVoteInfo> action2;
			do
			{
				action2 = action;
				Action<bool, TeamQuitVoteInfo> value2 = (Action<bool, TeamQuitVoteInfo>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024XW, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<TeamQuitVoteInfo> EventOnTeamQuitVoteTimeout
	{
		[CompilerGenerated]
		add
		{
			Action<TeamQuitVoteInfo> action = _0024yW;
			Action<TeamQuitVoteInfo> action2;
			do
			{
				action2 = action;
				Action<TeamQuitVoteInfo> value2 = (Action<TeamQuitVoteInfo>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024yW, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<TeamQuitVoteInfo> action = _0024yW;
			Action<TeamQuitVoteInfo> action2;
			do
			{
				action2 = action;
				Action<TeamQuitVoteInfo> value2 = (Action<TeamQuitVoteInfo>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024yW, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public BattleCompTeamVote(IBattleCompOwner _1, uint _1, uint _1, IBattleBaseEnv _1)
		: base(_1)
	{
		m_voteTimeout = _1;
		m_teamVoteCD = _1;
		_0024YW = _1;
	}

	public override bool _0024Fzc()
	{
		if (!base._0024Fzc())
		{
			return false;
		}
		m_battleCompFormationSetupBase = m_owner._0024PyC();
		m_battleCompController = m_owner._0024NyC();
		m_battleCompReferee = m_owner._0024SyC();
		return true;
	}

	public override bool _0024FqC()
	{
		if (!base._0024FqC())
		{
			return false;
		}
		return true;
	}

	public override void _0024Gzc(uint _1)
	{
		base._0024Gzc(_1);
		if (m_voteTimeout != 0 && m_quitVoteInfo != null && !m_quitVoteInfo.m_isConfirmQuit)
		{
			m_quitVoteInfo.m_voteStartDuration += _1;
			if (m_quitVoteInfo.m_voteStartDuration >= m_voteTimeout)
			{
				DebugUtility._0024Odb("team vote timeout");
				TeamQuitVoteInfo quitVoteInfo = m_quitVoteInfo;
				_0024vBb(quitVoteInfo);
			}
		}
	}

	public bool _0024MZC()
	{
		return m_quitVoteInfo != null;
	}

	public TeamQuitVoteInfo _0024nZC()
	{
		return m_quitVoteInfo;
	}

	public bool _0024NZC(ControllerId _1, out int _1)
	{
		if (!_0024oZC(_1, out _1))
		{
			return false;
		}
		_0024sBb(_1);
		_0024TBb(_1);
		if (_0024tBb(out var _2))
		{
			_0024SBb(_2);
		}
		return true;
	}

	public bool _0024oZC(ControllerId _1, out int _1)
	{
		_1 = 0;
		if (!m_battleCompFormationSetupBase._0024dtC())
		{
			_1 = 1077;
			return false;
		}
		if (m_quitVoteInfo != null)
		{
			_1 = 1074;
			return false;
		}
		if (ControllerIdHelper._0024Beb(_1) != BattleCamp.Attack)
		{
			_1 = -33;
			return false;
		}
		if (m_teamVoteCD != 0 && _0024zW != 0 && _0024YW._0024yXC() <= m_teamVoteCD + _0024zW)
		{
			_1 = 1078;
			return false;
		}
		return true;
	}

	public bool _0024OZC(ControllerId _1, TeamVoteStatus _1, out int _1)
	{
		if (!_0024pZC(_1, out _1))
		{
			return false;
		}
		m_quitVoteInfo._0024rBb(_1, _1);
		_0024uBb(_1, _1);
		if (_0024tBb(out var _2))
		{
			_0024SBb(_2);
		}
		return true;
	}

	public bool _0024pZC(ControllerId _1, out int _1)
	{
		_1 = 0;
		if (!m_battleCompFormationSetupBase._0024dtC())
		{
			_1 = 1077;
			return false;
		}
		if (ControllerIdHelper._0024Beb(_1) != BattleCamp.Attack)
		{
			_1 = -33;
			return false;
		}
		if (m_quitVoteInfo == null)
		{
			_1 = 1075;
			return false;
		}
		if (m_quitVoteInfo._0024QBb(_1))
		{
			_1 = 1076;
			return false;
		}
		return true;
	}

	public bool _0024PZC()
	{
		if (m_quitVoteInfo != null && m_quitVoteInfo.m_isConfirmQuit)
		{
			return true;
		}
		return false;
	}

	protected void _0024RBb()
	{
		m_quitVoteInfo = null;
	}

	protected void _0024sBb(ControllerId _1)
	{
		m_quitVoteInfo = new TeamQuitVoteInfo();
		m_quitVoteInfo.m_isConfirmQuit = false;
		m_quitVoteInfo.m_voteStartDuration = 0u;
		m_quitVoteInfo.m_voteResults.Add(new KeyValuePair<ControllerId, TeamVoteStatus>(_1, TeamVoteStatus.Favour));
		_0024zW = _0024YW._0024yXC();
		if (_0024zW == 0)
		{
			_0024zW = 500u;
		}
	}

	protected void _0024SBb(bool _1)
	{
		TeamQuitVoteInfo quitVoteInfo = m_quitVoteInfo;
		if (_1)
		{
			m_quitVoteInfo.m_isConfirmQuit = true;
		}
		else
		{
			_0024RBb();
		}
		DebugUtility._0024Odb("OnVoteEnd,isQuit={0}", _1);
		_0024UBb(_1, quitVoteInfo);
	}

	protected bool _0024tBb(out bool _1)
	{
		_1 = false;
		if (m_quitVoteInfo == null)
		{
			return false;
		}
		int num = 0;
		foreach (KeyValuePair<ControllerId, TeamVoteStatus> voteResult in m_quitVoteInfo.m_voteResults)
		{
			if (voteResult.Value == TeamVoteStatus.Favour)
			{
				num++;
			}
		}
		int num2 = 0;
		foreach (ControllerId controllerId in m_battleCompFormationSetupBase._0024YSC(BattleCamp.Attack))
		{
			int num3 = m_quitVoteInfo.m_voteResults.FindIndex((KeyValuePair<ControllerId, TeamVoteStatus> keyValuePair) => keyValuePair.Key == controllerId);
			if (num3 >= 0 && m_quitVoteInfo.m_voteResults.get_Item(num3).Value != TeamVoteStatus.Abstentions)
			{
				num2++;
			}
			else if (m_battleCompController._0024Uzc(controllerId) && !m_battleCompReferee._0024LVC(controllerId))
			{
				num2++;
			}
		}
		if (num > num2 / 2)
		{
			_1 = true;
			return true;
		}
		if ((double)(m_quitVoteInfo.m_voteResults.Count - num) >= Math.Ceiling((double)num2 / 2.0))
		{
			_1 = false;
			return true;
		}
		return false;
	}

	protected void _0024TBb(ControllerId _1)
	{
		if (_0024WW != null)
		{
			_0024WW(_1);
		}
	}

	protected void _0024uBb(ControllerId _1, TeamVoteStatus _1)
	{
		if (_0024xW != null)
		{
			_0024xW(_1, _1);
		}
	}

	protected void _0024UBb(bool _1, TeamQuitVoteInfo _1)
	{
		if (_0024XW != null)
		{
			_0024XW(_1, _1);
		}
	}

	protected void _0024vBb(TeamQuitVoteInfo _1)
	{
		if (_0024yW != null)
		{
			_0024yW(_1);
		}
	}
}
