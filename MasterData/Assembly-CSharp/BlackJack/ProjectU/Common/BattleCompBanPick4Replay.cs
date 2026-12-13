using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;

namespace BlackJack.ProjectU.Common;

public class BattleCompBanPick4Replay : BattleCompBase, IBattleCompBanPick, IBattleCompBase, IBattleBanPick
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
	private Action _0024OR;

	[CompilerGenerated]
	private Action _0024pR;

	private BanPickState _0024PR;

	private long _0024qR;

	protected BattleRecord m_battleRecord;

	protected IBattleCompFormationSetupBase m_compFormationSetup;

	protected IBattleCompController m_compController;

	public event Action EventOnBanPickSetupStart
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024OR;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024OR, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024OR;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024OR, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action EventOnBanPickSetupEnd
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024pR;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024pR, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024pR;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024pR, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public BattleCompBanPick4Replay(IBattleCompOwner _1, BattleRecord _1)
		: base(_1)
	{
		_0024PR = BanPickState.None;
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
		_0024PR = BanPickState.StartBanPick;
		if (_0024OR != null)
		{
			_0024OR();
		}
	}

	public bool _0024gSC()
	{
		return _0024PR == BanPickState.EndBanPick;
	}

	public bool _0024GSC(ControllerId _1, int _1)
	{
		return true;
	}

	public long _0024hSC()
	{
		return _0024qR;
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
		_1 = 0;
		return true;
	}

	public bool _0024dSC(ControllerId _1, List<int> _1, long _1, out int _1)
	{
		_1 = 0;
		return true;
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

	public BattleRecord _0024QmA()
	{
		return m_battleRecord;
	}

	public void _0024rmA(long _1)
	{
		_0024RmA(_1);
	}

	private void _0024RmA(long _1)
	{
		_0024PR = BanPickState.EndBanPick;
		_0024qR = _1;
		if (_0024pR != null)
		{
			_0024pR();
		}
	}
}
