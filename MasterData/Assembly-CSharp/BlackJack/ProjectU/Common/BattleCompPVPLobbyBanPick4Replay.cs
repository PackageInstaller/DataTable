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
	private Action _0024YS;

	[CompilerGenerated]
	private Action _0024zS;

	private BanPickState _0024ZS;

	private long _0024at;

	protected BattleRecord m_battleRecord;

	protected IBattleCompFormationSetupBase m_compFormationSetup;

	protected IBattleCompController m_compController;

	public event Action EventOnBanPickSetupStart
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024YS;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024YS, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024YS;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024YS, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action EventOnBanPickSetupEnd
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024zS;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024zS, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024zS;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024zS, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public BattleCompPVPLobbyBanPick4Replay(IBattleCompOwner p1, BattleRecord p2)
		: base(p1)
	{
		_0024ZS = BanPickState.None;
		m_battleRecord = p2;
	}

	public override bool _0024WeC()
	{
		m_compFormationSetup = m_owner._0024TDd();
		m_compController = m_owner._0024RDd();
		return base._0024WeC();
	}

	public override bool _0024IVC()
	{
		return base._0024IVC();
	}

	public override void _0024XeC(uint p1)
	{
		base._0024XeC(p1);
	}

	public void _0024IyC()
	{
		_0024ZS = BanPickState.StartBanPick;
		if (_0024YS != null)
		{
			_0024YS();
		}
	}

	public bool _0024jyC()
	{
		return _0024ZS == BanPickState.EndBanPick;
	}

	public bool _0024JyC(ControllerId p1, int p2)
	{
		return true;
	}

	public long _0024kyC()
	{
		return _0024at;
	}

	public void _0024KyC(string p1, List<CharInstanceInfo> p2, List<CharInstanceInfo> p3, List<CharInstanceInfo> p4)
	{
	}

	public bool _0024cyC(ControllerId p1, int p2, List<int> p3, out int p4)
	{
		p4 = 0;
		return true;
	}

	public bool _0024CyC(ControllerId p1, int p2, List<int> p3, long p4, out int p5, ref List<CharInstanceInfo> p6)
	{
		p5 = 0;
		return true;
	}

	public bool _0024dyC(out ControllerId p1, out int p2, out List<int> p3, out List<CharInstanceInfo> p4)
	{
		p1 = ControllerId.ControllerId_AttackPlayer0;
		p2 = 1;
		p3 = null;
		p4 = null;
		return true;
	}

	public int _0024DyC()
	{
		return 0;
	}

	public IEnumerable<BanPickInfo> _0024eyC(string p1)
	{
		return null;
	}

	public bool _0024EyC(ControllerId p1, bool p2, out int p3)
	{
		p3 = 0;
		return true;
	}

	public bool _0024fyC(ControllerId p1, bool p2, long p3, out int p4)
	{
		p4 = 0;
		return true;
	}

	public bool _0024FyC(ControllerId p1, List<int> p2, out int p3)
	{
		p3 = 1081;
		return false;
	}

	public bool _0024gyC(ControllerId p1, List<int> p2, long p3, out int p4)
	{
		p4 = 1081;
		return false;
	}

	public string _0024GyC()
	{
		ControllerId p = BattleTeamControllerHelper._0024hEb(BattleCamp.Attack, 0);
		return m_compFormationSetup._0024cYC(p);
	}

	public bool _0024hyC()
	{
		return true;
	}

	public int _0024HyC(ControllerId p1)
	{
		return 0;
	}

	public bool _0024iyC(ControllerId p1)
	{
		return false;
	}

	public BattleRecord _0024GoA()
	{
		return m_battleRecord;
	}

	public void _0024hoA(long p1)
	{
		_0024HoA(p1);
	}

	private void _0024HoA(long p1)
	{
		_0024ZS = BanPickState.EndBanPick;
		_0024at = p1;
		if (_0024zS != null)
		{
			_0024zS();
		}
	}
}
