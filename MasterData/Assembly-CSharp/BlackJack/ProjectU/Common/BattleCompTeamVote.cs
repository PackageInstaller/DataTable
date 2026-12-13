using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;

namespace BlackJack.ProjectU.Common;

public class BattleCompTeamVote : BattleCompBase, IBattleCompTeamVote, IBattleCompBase, IBattleTeamVote
{
	[CompilerGenerated]
	private Action<ControllerId> _0024ZW;

	[CompilerGenerated]
	private Action<ControllerId, TeamVoteStatus> _0024ax;

	[CompilerGenerated]
	private Action<bool, TeamQuitVoteInfo> _0024Ax;

	[CompilerGenerated]
	private Action<TeamQuitVoteInfo> _0024bx;

	protected TeamQuitVoteInfo m_quitVoteInfo;

	protected readonly uint m_voteTimeout;

	protected readonly uint m_teamVoteCD;

	private readonly IBattleBaseEnv _0024Bx;

	private uint _0024cx;

	protected IBattleCompFormationSetupBase m_battleCompFormationSetupBase;

	protected IBattleCompController m_battleCompController;

	protected IBattleCompReferee m_battleCompReferee;

	public event Action<ControllerId> EventOnStartTeamQuitVote
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId> action = _0024ZW;
			Action<ControllerId> action2;
			do
			{
				action2 = action;
				Action<ControllerId> value2 = (Action<ControllerId>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024ZW, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId> action = _0024ZW;
			Action<ControllerId> action2;
			do
			{
				action2 = action;
				Action<ControllerId> value2 = (Action<ControllerId>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024ZW, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, TeamVoteStatus> EventOnJoinTeamQuitVote
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, TeamVoteStatus> action = _0024ax;
			Action<ControllerId, TeamVoteStatus> action2;
			do
			{
				action2 = action;
				Action<ControllerId, TeamVoteStatus> value2 = (Action<ControllerId, TeamVoteStatus>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024ax, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, TeamVoteStatus> action = _0024ax;
			Action<ControllerId, TeamVoteStatus> action2;
			do
			{
				action2 = action;
				Action<ControllerId, TeamVoteStatus> value2 = (Action<ControllerId, TeamVoteStatus>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024ax, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<bool, TeamQuitVoteInfo> EventOnNotifyTeamQuitVoteResult
	{
		[CompilerGenerated]
		add
		{
			Action<bool, TeamQuitVoteInfo> action = _0024Ax;
			Action<bool, TeamQuitVoteInfo> action2;
			do
			{
				action2 = action;
				Action<bool, TeamQuitVoteInfo> value2 = (Action<bool, TeamQuitVoteInfo>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Ax, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<bool, TeamQuitVoteInfo> action = _0024Ax;
			Action<bool, TeamQuitVoteInfo> action2;
			do
			{
				action2 = action;
				Action<bool, TeamQuitVoteInfo> value2 = (Action<bool, TeamQuitVoteInfo>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Ax, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<TeamQuitVoteInfo> EventOnTeamQuitVoteTimeout
	{
		[CompilerGenerated]
		add
		{
			Action<TeamQuitVoteInfo> action = _0024bx;
			Action<TeamQuitVoteInfo> action2;
			do
			{
				action2 = action;
				Action<TeamQuitVoteInfo> value2 = (Action<TeamQuitVoteInfo>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024bx, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<TeamQuitVoteInfo> action = _0024bx;
			Action<TeamQuitVoteInfo> action2;
			do
			{
				action2 = action;
				Action<TeamQuitVoteInfo> value2 = (Action<TeamQuitVoteInfo>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024bx, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public BattleCompTeamVote(IBattleCompOwner _1, uint _1, uint _1, IBattleBaseEnv _1)
		: base(_1)
	{
		m_voteTimeout = _1;
		m_teamVoteCD = _1;
		_0024Bx = _1;
	}

	public override bool _0024BDC()
	{
		if (!base._0024BDC())
		{
			return false;
		}
		m_battleCompFormationSetupBase = m_owner._0024RCd();
		m_battleCompController = m_owner._0024PCd();
		m_battleCompReferee = m_owner._0024UCd();
		return true;
	}

	public override bool _0024iUC()
	{
		if (!base._0024iUC())
		{
			return false;
		}
		return true;
	}

	public override void _0024CDC(uint _1)
	{
		base._0024CDC(_1);
		if (m_voteTimeout != 0 && m_quitVoteInfo != null && !m_quitVoteInfo.m_isConfirmQuit)
		{
			m_quitVoteInfo.m_voteStartDuration += _1;
			if (m_quitVoteInfo.m_voteStartDuration >= m_voteTimeout)
			{
				DebugUtility._0024qdb("team vote timeout");
				TeamQuitVoteInfo quitVoteInfo = m_quitVoteInfo;
				_0024WBb(quitVoteInfo);
			}
		}
	}

	public bool _0024Oed()
	{
		return m_quitVoteInfo != null;
	}

	public TeamQuitVoteInfo _0024ped()
	{
		return m_quitVoteInfo;
	}

	public bool _0024Ped(ControllerId _1, out int _1)
	{
		if (!_0024qed(_1, out _1))
		{
			return false;
		}
		_0024TBb(_1);
		_0024vBb(_1);
		if (_0024UBb(out var _2))
		{
			_0024uBb(_2);
		}
		return true;
	}

	public bool _0024qed(ControllerId _1, out int _1)
	{
		_1 = 0;
		if (!m_battleCompFormationSetupBase._0024FXC())
		{
			_1 = 1077;
			return false;
		}
		if (m_quitVoteInfo != null)
		{
			_1 = 1074;
			return false;
		}
		if (ControllerIdHelper._0024deb(_1) != BattleCamp.Attack)
		{
			_1 = -33;
			return false;
		}
		if (m_teamVoteCD != 0 && _0024cx != 0 && _0024Bx._0024aCd() <= m_teamVoteCD + _0024cx)
		{
			_1 = 1078;
			return false;
		}
		return true;
	}

	public bool _0024Qed(ControllerId _1, TeamVoteStatus _1, out int _1)
	{
		if (!_0024red(_1, out _1))
		{
			return false;
		}
		m_quitVoteInfo._0024SBb(_1, _1);
		_0024VBb(_1, _1);
		if (_0024UBb(out var _2))
		{
			_0024uBb(_2);
		}
		return true;
	}

	public bool _0024red(ControllerId _1, out int _1)
	{
		_1 = 0;
		if (!m_battleCompFormationSetupBase._0024FXC())
		{
			_1 = 1077;
			return false;
		}
		if (ControllerIdHelper._0024deb(_1) != BattleCamp.Attack)
		{
			_1 = -33;
			return false;
		}
		if (m_quitVoteInfo == null)
		{
			_1 = 1075;
			return false;
		}
		if (m_quitVoteInfo._0024sBb(_1))
		{
			_1 = 1076;
			return false;
		}
		return true;
	}

	public bool _0024Red()
	{
		if (m_quitVoteInfo != null && m_quitVoteInfo.m_isConfirmQuit)
		{
			return true;
		}
		return false;
	}

	protected void _0024tBb()
	{
		m_quitVoteInfo = null;
	}

	protected void _0024TBb(ControllerId _1)
	{
		m_quitVoteInfo = new TeamQuitVoteInfo();
		m_quitVoteInfo.m_isConfirmQuit = false;
		m_quitVoteInfo.m_voteStartDuration = 0u;
		m_quitVoteInfo.m_voteResults.Add(new KeyValuePair<ControllerId, TeamVoteStatus>(_1, TeamVoteStatus.Favour));
		_0024cx = _0024Bx._0024aCd();
		if (_0024cx == 0)
		{
			_0024cx = 500u;
		}
	}

	protected void _0024uBb(bool _1)
	{
		TeamQuitVoteInfo quitVoteInfo = m_quitVoteInfo;
		if (_1)
		{
			m_quitVoteInfo.m_isConfirmQuit = true;
		}
		else
		{
			_0024tBb();
		}
		DebugUtility._0024qdb("OnVoteEnd,isQuit={0}", _1);
		_0024wBb(_1, quitVoteInfo);
	}

	protected bool _0024UBb(out bool _1)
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
		foreach (ControllerId controllerId in m_battleCompFormationSetupBase._0024bXC(BattleCamp.Attack))
		{
			int num3 = m_quitVoteInfo.m_voteResults.FindIndex((KeyValuePair<ControllerId, TeamVoteStatus> keyValuePair) => keyValuePair.Key == controllerId);
			if (num3 >= 0 && m_quitVoteInfo.m_voteResults.get_Item(num3).Value != TeamVoteStatus.Abstentions)
			{
				num2++;
			}
			else if (m_battleCompController._0024QDC(controllerId) && !m_battleCompReferee._0024Nad(controllerId))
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

	protected void _0024vBb(ControllerId _1)
	{
		if (_0024ZW != null)
		{
			_0024ZW(_1);
		}
	}

	protected void _0024VBb(ControllerId _1, TeamVoteStatus _1)
	{
		if (_0024ax != null)
		{
			_0024ax(_1, _1);
		}
	}

	protected void _0024wBb(bool _1, TeamQuitVoteInfo _1)
	{
		if (_0024Ax != null)
		{
			_0024Ax(_1, _1);
		}
	}

	protected void _0024WBb(TeamQuitVoteInfo _1)
	{
		if (_0024bx != null)
		{
			_0024bx(_1);
		}
	}
}
