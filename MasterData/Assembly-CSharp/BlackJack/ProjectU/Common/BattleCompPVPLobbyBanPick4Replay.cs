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
	private Action _0024OS;

	[CompilerGenerated]
	private Action _0024pS;

	private BanPickState _0024PS;

	private long _0024qS;

	protected BattleRecord m_battleRecord;

	protected IBattleCompFormationSetupBase m_compFormationSetup;

	protected IBattleCompController m_compController;

	public event Action EventOnBanPickSetupStart
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024OS;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024OS, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024OS;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024OS, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action EventOnBanPickSetupEnd
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024pS;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024pS, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024pS;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024pS, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public BattleCompPVPLobbyBanPick4Replay(IBattleCompOwner _1, BattleRecord _1)
		: base(_1)
	{
		_0024PS = BanPickState.None;
		m_battleRecord = _1;
	}

	public override bool _0024BDC()
	{
		m_compFormationSetup = m_owner._0024RCd();
		m_compController = m_owner._0024PCd();
		return base._0024BDC();
	}

	public override bool _0024iUC()
	{
		return base._0024iUC();
	}

	public override void _0024CDC(uint _1)
	{
		base._0024CDC(_1);
	}

	public void _0024ixC()
	{
		_0024PS = BanPickState.StartBanPick;
		if (_0024OS != null)
		{
			_0024OS();
		}
	}

	public bool _0024IxC()
	{
		return _0024PS == BanPickState.EndBanPick;
	}

	public bool _0024jxC(ControllerId _1, int _1)
	{
		return true;
	}

	public long _0024JxC()
	{
		return _0024qS;
	}

	public void _0024kxC(string _1, List<CharInstanceInfo> _1, List<CharInstanceInfo> _1, List<CharInstanceInfo> _1)
	{
	}

	public bool _0024BxC(ControllerId _1, int _1, List<int> _1, out int _1)
	{
		_1 = 0;
		return true;
	}

	public bool _0024cxC(ControllerId _1, int _1, List<int> _1, long _1, out int _1, ref List<CharInstanceInfo> _1)
	{
		_1 = 0;
		return true;
	}

	public bool _0024CxC(out ControllerId _1, out int _1, out List<int> _1, out List<CharInstanceInfo> _1)
	{
		_1 = ControllerId.ControllerId_AttackPlayer0;
		_1 = 1;
		_1 = null;
		_1 = null;
		return true;
	}

	public int _0024dxC()
	{
		return 0;
	}

	public IEnumerable<BanPickInfo> _0024DxC(string _1)
	{
		return null;
	}

	public bool _0024exC(ControllerId _1, bool _1, out int _1)
	{
		_1 = 0;
		return true;
	}

	public bool _0024ExC(ControllerId _1, bool _1, long _1, out int _1)
	{
		_1 = 0;
		return true;
	}

	public bool _0024fxC(ControllerId _1, List<int> _1, out int _1)
	{
		_1 = 1081;
		return false;
	}

	public bool _0024FxC(ControllerId _1, List<int> _1, long _1, out int _1)
	{
		_1 = 1081;
		return false;
	}

	public string _0024gxC()
	{
		ControllerId controllerId = BattleTeamControllerHelper._0024Beb(BattleCamp.Attack, 0);
		return m_compFormationSetup._0024BXC(controllerId);
	}

	public bool _0024GxC()
	{
		return true;
	}

	public int _0024hxC(ControllerId _1)
	{
		return 0;
	}

	public bool _0024HxC(ControllerId _1)
	{
		return false;
	}

	public BattleRecord _0024QNA()
	{
		return m_battleRecord;
	}

	public void _0024rNA(long _1)
	{
		_0024RNA(_1);
	}

	private void _0024RNA(long _1)
	{
		_0024PS = BanPickState.EndBanPick;
		_0024qS = _1;
		if (_0024pS != null)
		{
			_0024pS();
		}
	}
}
