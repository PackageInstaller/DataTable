using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;

namespace BlackJack.ProjectU.Common;

public class BattleCompTeamVote : BattleCompBase, IBattleCompTeamVote, IBattleCompBase, IBattleTeamVote
{
	[CompilerGenerated]
	private Action<ControllerId> _0024qx;

	[CompilerGenerated]
	private Action<ControllerId, TeamVoteStatus> _0024Qx;

	[CompilerGenerated]
	private Action<bool, TeamQuitVoteInfo> _0024rx;

	[CompilerGenerated]
	private Action<TeamQuitVoteInfo> _0024Rx;

	protected TeamQuitVoteInfo m_quitVoteInfo;

	protected readonly uint m_voteTimeout;

	protected readonly uint m_teamVoteCD;

	private readonly IBattleBaseEnv _0024sx;

	private uint _0024Sx;

	protected IBattleCompFormationSetupBase m_battleCompFormationSetupBase;

	protected IBattleCompController m_battleCompController;

	protected IBattleCompReferee m_battleCompReferee;

	public event Action<ControllerId> EventOnStartTeamQuitVote
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId> action = _0024qx;
			Action<ControllerId> action2;
			do
			{
				action2 = action;
				Action<ControllerId> value2 = (Action<ControllerId>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024qx, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId> action = _0024qx;
			Action<ControllerId> action2;
			do
			{
				action2 = action;
				Action<ControllerId> value2 = (Action<ControllerId>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024qx, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, TeamVoteStatus> EventOnJoinTeamQuitVote
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, TeamVoteStatus> action = _0024Qx;
			Action<ControllerId, TeamVoteStatus> action2;
			do
			{
				action2 = action;
				Action<ControllerId, TeamVoteStatus> value2 = (Action<ControllerId, TeamVoteStatus>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Qx, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, TeamVoteStatus> action = _0024Qx;
			Action<ControllerId, TeamVoteStatus> action2;
			do
			{
				action2 = action;
				Action<ControllerId, TeamVoteStatus> value2 = (Action<ControllerId, TeamVoteStatus>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Qx, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<bool, TeamQuitVoteInfo> EventOnNotifyTeamQuitVoteResult
	{
		[CompilerGenerated]
		add
		{
			Action<bool, TeamQuitVoteInfo> action = _0024rx;
			Action<bool, TeamQuitVoteInfo> action2;
			do
			{
				action2 = action;
				Action<bool, TeamQuitVoteInfo> value2 = (Action<bool, TeamQuitVoteInfo>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024rx, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<bool, TeamQuitVoteInfo> action = _0024rx;
			Action<bool, TeamQuitVoteInfo> action2;
			do
			{
				action2 = action;
				Action<bool, TeamQuitVoteInfo> value2 = (Action<bool, TeamQuitVoteInfo>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024rx, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<TeamQuitVoteInfo> EventOnTeamQuitVoteTimeout
	{
		[CompilerGenerated]
		add
		{
			Action<TeamQuitVoteInfo> action = _0024Rx;
			Action<TeamQuitVoteInfo> action2;
			do
			{
				action2 = action;
				Action<TeamQuitVoteInfo> value2 = (Action<TeamQuitVoteInfo>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Rx, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<TeamQuitVoteInfo> action = _0024Rx;
			Action<TeamQuitVoteInfo> action2;
			do
			{
				action2 = action;
				Action<TeamQuitVoteInfo> value2 = (Action<TeamQuitVoteInfo>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Rx, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public BattleCompTeamVote(IBattleCompOwner p1, uint p2, uint p3, IBattleBaseEnv p4)
		: base(p1)
	{
		m_voteTimeout = p2;
		m_teamVoteCD = p3;
		_0024sx = p4;
	}

	public override bool _0024WeC()
	{
		if (!base._0024WeC())
		{
			return false;
		}
		m_battleCompFormationSetupBase = m_owner._0024TDd();
		m_battleCompController = m_owner._0024RDd();
		m_battleCompReferee = m_owner._0024WDd();
		return true;
	}

	public override bool _0024IVC()
	{
		if (!base._0024IVC())
		{
			return false;
		}
		return true;
	}

	public override void _0024XeC(uint p1)
	{
		base._0024XeC(p1);
		if (m_voteTimeout != 0 && m_quitVoteInfo != null && !m_quitVoteInfo.m_isConfirmQuit)
		{
			m_quitVoteInfo.m_voteStartDuration += p1;
			if (m_quitVoteInfo.m_voteStartDuration >= m_voteTimeout)
			{
				DebugUtility._0024VDb("team vote timeout");
				TeamQuitVoteInfo quitVoteInfo = m_quitVoteInfo;
				_0024BCb(quitVoteInfo);
			}
		}
	}

	public bool _0024Qfd()
	{
		return m_quitVoteInfo != null;
	}

	public TeamQuitVoteInfo _0024rfd()
	{
		return m_quitVoteInfo;
	}

	public bool _0024Rfd(ControllerId p1, out int p2)
	{
		if (!_0024sfd(p1, out p2))
		{
			return false;
		}
		_0024Ycb(p1);
		_0024aCb(p1);
		if (_0024Zcb(out var p3))
		{
			_0024zcb(p3);
		}
		return true;
	}

	public bool _0024sfd(ControllerId p1, out int p2)
	{
		p2 = 0;
		if (!m_battleCompFormationSetupBase._0024gYC())
		{
			p2 = 1077;
			return false;
		}
		if (m_quitVoteInfo != null)
		{
			p2 = 1074;
			return false;
		}
		if (ControllerIdHelper._0024IEb(p1) != BattleCamp.Attack)
		{
			p2 = -33;
			return false;
		}
		if (m_teamVoteCD != 0 && _0024Sx != 0 && _0024sx._0024cDd() <= m_teamVoteCD + _0024Sx)
		{
			p2 = 1078;
			return false;
		}
		return true;
	}

	public bool _0024Sfd(ControllerId p1, TeamVoteStatus p2, out int p3)
	{
		if (!_0024tfd(p1, out p3))
		{
			return false;
		}
		m_quitVoteInfo._0024Xcb(p1, p2);
		_0024ACb(p1, p2);
		if (_0024Zcb(out var p4))
		{
			_0024zcb(p4);
		}
		return true;
	}

	public bool _0024tfd(ControllerId p1, out int p2)
	{
		p2 = 0;
		if (!m_battleCompFormationSetupBase._0024gYC())
		{
			p2 = 1077;
			return false;
		}
		if (ControllerIdHelper._0024IEb(p1) != BattleCamp.Attack)
		{
			p2 = -33;
			return false;
		}
		if (m_quitVoteInfo == null)
		{
			p2 = 1075;
			return false;
		}
		if (m_quitVoteInfo._0024xcb(p1))
		{
			p2 = 1076;
			return false;
		}
		return true;
	}

	public bool _0024Tfd()
	{
		if (m_quitVoteInfo != null && m_quitVoteInfo.m_isConfirmQuit)
		{
			return true;
		}
		return false;
	}

	protected void _0024ycb()
	{
		m_quitVoteInfo = null;
	}

	protected void _0024Ycb(ControllerId p1)
	{
		m_quitVoteInfo = new TeamQuitVoteInfo();
		m_quitVoteInfo.m_isConfirmQuit = false;
		m_quitVoteInfo.m_voteStartDuration = 0u;
		m_quitVoteInfo.m_voteResults.Add(new KeyValuePair<ControllerId, TeamVoteStatus>(p1, TeamVoteStatus.Favour));
		_0024Sx = _0024sx._0024cDd();
		if (_0024Sx == 0)
		{
			_0024Sx = 500u;
		}
	}

	protected void _0024zcb(bool p1)
	{
		TeamQuitVoteInfo quitVoteInfo = m_quitVoteInfo;
		if (p1)
		{
			m_quitVoteInfo.m_isConfirmQuit = true;
		}
		else
		{
			_0024ycb();
		}
		DebugUtility._0024VDb("OnVoteEnd,isQuit={0}", p1);
		_0024bCb(p1, quitVoteInfo);
	}

	protected bool _0024Zcb(out bool p1)
	{
		p1 = false;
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
		foreach (ControllerId controllerId in m_battleCompFormationSetupBase._0024BYC(BattleCamp.Attack))
		{
			int num3 = m_quitVoteInfo.m_voteResults.FindIndex((KeyValuePair<ControllerId, TeamVoteStatus> keyValuePair) => keyValuePair.Key == controllerId);
			if (num3 >= 0 && m_quitVoteInfo.m_voteResults.get_Item(num3).Value != TeamVoteStatus.Abstentions)
			{
				num2++;
			}
			else if (m_battleCompController._0024LEC(controllerId) && !m_battleCompReferee._0024Obd(controllerId))
			{
				num2++;
			}
		}
		if (num > num2 / 2)
		{
			p1 = true;
			return true;
		}
		if ((double)(m_quitVoteInfo.m_voteResults.Count - num) >= Math.Ceiling((double)num2 / 2.0))
		{
			p1 = false;
			return true;
		}
		return false;
	}

	protected void _0024aCb(ControllerId p1)
	{
		if (_0024qx != null)
		{
			_0024qx(p1);
		}
	}

	protected void _0024ACb(ControllerId p1, TeamVoteStatus p2)
	{
		if (_0024Qx != null)
		{
			_0024Qx(p1, p2);
		}
	}

	protected void _0024bCb(bool p1, TeamQuitVoteInfo p2)
	{
		if (_0024rx != null)
		{
			_0024rx(p1, p2);
		}
	}

	protected void _0024BCb(TeamQuitVoteInfo p1)
	{
		if (_0024Rx != null)
		{
			_0024Rx(p1);
		}
	}
}
