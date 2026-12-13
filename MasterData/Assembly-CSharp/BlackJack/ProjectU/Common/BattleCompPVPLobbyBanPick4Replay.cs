using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;

namespace BlackJack.ProjectU.Common;

public class BattleCompPVPLobbyBanPick4Replay : BattleCompBase, IBattleCompBanPick, IBattleCompBase, IBattleBanPick
{
	private enum BanPickState
	{
		None,
		SetFirstAction,
		UpdatePrepareTeam,
		StartBanPick,
		EndBanPick
	}

	[CompilerGenerated]
	private Action _0024KS;

	[CompilerGenerated]
	private Action _0024lS;

	private BanPickState _0024LS;

	private long _0024mS;

	protected BattleRecord m_battleRecord;

	protected IBattleCompFormationSetupBase m_compFormationSetup;

	protected IBattleCompController m_compController;

	public event Action EventOnBanPickSetupStart
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024KS;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024KS, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024KS;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024KS, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action EventOnBanPickSetupEnd
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024lS;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024lS, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024lS;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024lS, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public BattleCompPVPLobbyBanPick4Replay(IBattleCompOwner _1, BattleRecord _1)
		: base(_1)
	{
		_0024LS = BanPickState.None;
		m_battleRecord = _1;
	}

	public override bool _0024Fzc()
	{
		m_compFormationSetup = m_owner._0024PyC();
		m_compController = m_owner._0024NyC();
		return base._0024Fzc();
	}

	public override bool _0024FqC()
	{
		return base._0024FqC();
	}

	public override void _0024Gzc(uint _1)
	{
		base._0024Gzc(_1);
	}

	public void _0024FSC()
	{
		_0024LS = BanPickState.StartBanPick;
		if (_0024KS != null)
		{
			_0024KS();
		}
	}

	public bool _0024gSC()
	{
		return _0024LS == BanPickState.EndBanPick;
	}

	public bool _0024GSC(ControllerId _1, int _1)
	{
		return true;
	}

	public long _0024hSC()
	{
		return _0024mS;
	}

	public void _0024HSC(string _1, List<CharInstanceInfo> _1, List<CharInstanceInfo> _1, List<CharInstanceInfo> _1)
	{
	}

	public bool _0024zsC(ControllerId _1, int _1, List<int> _1, out int _1)
	{
		_1 = 0;
		return true;
	}

	public bool _0024ZsC(ControllerId _1, int _1, List<int> _1, long _1, out int _1, ref List<CharInstanceInfo> _1)
	{
		_1 = 0;
		return true;
	}

	public bool _0024aSC(out ControllerId _1, out int _1, out List<int> _1, out List<CharInstanceInfo> _1)
	{
		_1 = ControllerId.ControllerId_AttackPlayer0;
		_1 = 1;
		_1 = null;
		_1 = null;
		return true;
	}

	public int _0024ASC()
	{
		return 0;
	}

	public IEnumerable<BanPickInfo> _0024bSC(string _1)
	{
		return null;
	}

	public bool _0024BSC(ControllerId _1, bool _1, out int _1)
	{
		_1 = 0;
		return true;
	}

	public bool _0024cSC(ControllerId _1, bool _1, long _1, out int _1)
	{
		_1 = 0;
		return true;
	}

	public bool _0024CSC(ControllerId _1, List<int> _1, out int _1)
	{
		_1 = 1081;
		return false;
	}

	public bool _0024dSC(ControllerId _1, List<int> _1, long _1, out int _1)
	{
		_1 = 1081;
		return false;
	}

	public string _0024DSC()
	{
		ControllerId controllerId = BattleTeamControllerHelper._0024aeb(BattleCamp.Attack, 0);
		return m_compFormationSetup._0024zSC(controllerId);
	}

	public bool _0024eSC()
	{
		return true;
	}

	public int _0024ESC(ControllerId _1)
	{
		return 0;
	}

	public bool _0024fSC(ControllerId _1)
	{
		return false;
	}

	public BattleRecord _0024mNA()
	{
		return m_battleRecord;
	}

	public void _0024MNA(long _1)
	{
		_0024nNA(_1);
	}

	private void _0024nNA(long _1)
	{
		_0024LS = BanPickState.EndBanPick;
		_0024mS = _1;
		if (_0024lS != null)
		{
			_0024lS();
		}
	}
}
