using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleCompAssist : BattleCompBase, IBattleCompAssist, IBattleCompBase, IBattleAssist
{
	private readonly List<int> _0024YU = new List<int>();

	private readonly List<int> _0024zU = new List<int>();

	private IBattleCompActorContainer _0024ZU;

	private IBattleCompFormationSetupBase _0024av;

	private IBattleCompRecord _0024Av;

	[CompilerGenerated]
	private Action<ControllerId, int> _0024bv;

	private Func<ConfigDataBattleAssistInfo, BattleActorChar, bool> _0024Bv = (ConfigDataBattleAssistInfo configDataBattleAssistInfo, BattleActorChar battleActorChar) => ((configDataBattleAssistInfo.AssistType != BattleAssistType.BattleAssistType_PlayerAssist && configDataBattleAssistInfo.AssistType != BattleAssistType.BattleAssistType_FaBaoAssist) || (battleActorChar._0024kbC() != BattleTeamType.TeamANpc && battleActorChar._0024kbC() != BattleTeamType.TeamBNpc && battleActorChar._0024kbC() != BattleTeamType.Env && battleActorChar._0024DbC() != BattleActorSourceType.Init && (battleActorChar._0024NeC() || battleActorChar._0024DbC() != BattleActorSourceType.Summon || battleActorChar.MasterID > 0))) ? true : false;

	public event Action<ControllerId, int> EventOnSetBattleAssist
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, int> action = _0024bv;
			Action<ControllerId, int> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int> value2 = (Action<ControllerId, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024bv, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, int> action = _0024bv;
			Action<ControllerId, int> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int> value2 = (Action<ControllerId, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024bv, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public BattleCompAssist(IBattleCompOwner _1, List<int> _1 = null, List<int> _1 = null)
		: base(_1)
	{
		if (_1 != null)
		{
			_0024YU.AddRange(_1);
		}
		if (_1 != null)
		{
			_0024zU.AddRange(_1);
		}
	}

	public override bool _0024Fzc()
	{
		if (!base._0024Fzc())
		{
			return false;
		}
		_0024ZU = m_owner._0024pyC();
		_0024av = m_owner._0024PyC();
		_0024Av = m_owner._0024tyC();
		foreach (int item in _0024YU)
		{
			_0024Av._0024ywC(BattleCamp.Attack, item);
		}
		foreach (int item2 in _0024zU)
		{
			_0024Av._0024ywC(BattleCamp.Defend, item2);
		}
		return true;
	}

	public override bool _0024FqC()
	{
		if (!base._0024FqC())
		{
			return false;
		}
		if (m_compBasicCtx._0024hzc().AttackBatteAssistId != 0)
		{
			_0024YU.Add(m_compBasicCtx._0024hzc().AttackBatteAssistId);
		}
		if (m_compBasicCtx._0024hzc().DefendBatteAssistId != 0)
		{
			_0024zU.Add(m_compBasicCtx._0024hzc().DefendBatteAssistId);
		}
		_0024YU.Sort();
		_0024zU.Sort();
		m_owner._0024uyC()._0024CxC((BattleTeamPlayer battleTeamPlayer) =>
		{
			BattleCamp battleCamp = battleTeamPlayer._0024QHA();
			int num = _0024OXC(battleCamp);
			if (num > 0 && !_0024QXC(battleCamp, num, out var _, out var _))
			{
				_0024qXC(battleCamp, num);
			}
		});
		return true;
	}

	protected void _0024jwA(BattleTeamPlayer _1)
	{
		BattleCamp battleCamp = _1._0024QHA();
		int num = _0024OXC(battleCamp);
		if (num > 0 && !_0024QXC(battleCamp, num, out var _, out var _))
		{
			_0024qXC(battleCamp, num);
		}
	}

	public List<int> _0024oXC(BattleCamp _1)
	{
		List<int> list = new List<int>();
		switch (_1)
		{
		case BattleCamp.Attack:
			list.AddRange(_0024YU);
			break;
		case BattleCamp.Defend:
			list.AddRange(_0024zU);
			break;
		}
		return list;
	}

	public int _0024OXC(BattleCamp _1)
	{
		foreach (int item in _0024oXC(_1))
		{
			ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(item);
			if (configDataBattleAssistInfo != null && configDataBattleAssistInfo.AssistType == BattleAssistType.BattleAssistType_PlayerAssist)
			{
				return item;
			}
		}
		return 0;
	}

	public bool _0024pXC(BattleCamp _1, int _1, ControllerId _1, out int _1)
	{
		_1 = 0;
		ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(_1);
		if (configDataBattleAssistInfo == null)
		{
			_1 = -33;
			return false;
		}
		if (_0024oXC(_1).Contains(_1))
		{
			return true;
		}
		if (configDataBattleAssistInfo.AssistType == BattleAssistType.BattleAssistType_PlayerAssist && _1 != ControllerId.ControllerId_AttackPlayer0 && _1 != ControllerId.ControllerId_DefendPlayer0)
		{
			_1 = 1050;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024PXC(ControllerId _1, int _1, out int _1)
	{
		if (_0024av._0024dtC())
		{
			_1 = 1046;
			return false;
		}
		_1 = 0;
		ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(_1);
		if (configDataBattleAssistInfo == null)
		{
			_1 = -33;
			return false;
		}
		BattleCamp battleCamp = ControllerIdHelper._0024Beb(_1);
		List<int> list = _0024oXC(battleCamp);
		if (list.Contains(_1))
		{
			return true;
		}
		if (configDataBattleAssistInfo.AssistType != BattleAssistType.BattleAssistType_PlayerAssist)
		{
			_1 = 1052;
			return false;
		}
		if (_1 != ControllerId.ControllerId_AttackPlayer0 && _1 != ControllerId.ControllerId_DefendPlayer0)
		{
			_1 = 1050;
			return false;
		}
		bool flag = false;
		foreach (BattleActorChar item in _0024ZU._0024NqC())
		{
			if (!item._0024NeC() || (item._0024kbC() != BattleTeamType.TeamA && item._0024kbC() != BattleTeamType.TeamB && item._0024kbC() != BattleTeamType.TeamC))
			{
				continue;
			}
			if (_0024kwA())
			{
				if (item._0024ZfC().Contains(_1))
				{
					flag = true;
					break;
				}
			}
			else if (configDataBattleAssistInfo.EyeCharacter == item._0024QeC())
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			_1 = 1068;
			return false;
		}
		foreach (int item2 in list)
		{
			if (ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(item2).AssistType == BattleAssistType.BattleAssistType_PlayerAssist)
			{
				_0024qXC(battleCamp, item2);
			}
		}
		switch (battleCamp)
		{
		case BattleCamp.Attack:
			_0024YU.Add(_1);
			_0024YU.Sort();
			break;
		case BattleCamp.Defend:
			_0024zU.Add(_1);
			_0024zU.Sort();
			break;
		}
		_0024Av._0024ywC(battleCamp, _1);
		if (_0024bv != null)
		{
			_0024bv(_1, _1);
		}
		return true;
	}

	public bool _0024qXC(BattleCamp _1, int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(_1) == null)
		{
			return false;
		}
		switch (_1)
		{
		case BattleCamp.Attack:
			if (!_0024YU.Contains(_1))
			{
				return false;
			}
			_0024YU.Remove(_1);
			break;
		case BattleCamp.Defend:
			if (!_0024zU.Contains(_1))
			{
				return false;
			}
			_0024zU.Remove(_1);
			break;
		}
		_0024Av._0024YwC(_1, _1);
		return false;
	}

	public bool _0024QXC(BattleCamp _1, int _1, out int _1, out List<int> _1)
	{
		_1 = 0;
		_1 = new List<int>();
		List<CharAssistUint> list = new List<CharAssistUint>();
		if (ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(_1).AssistType == BattleAssistType.BattleAssistType_PlayerAssist)
		{
			foreach (ControllerId item2 in _0024av._0024YSC(_1))
			{
				foreach (int item3 in _0024av._0024qSC(item2))
				{
					CharAssistUint item = new CharAssistUint
					{
						m_charId = item3,
						m_controllerId = item2
					};
					if (!list.Contains(item))
					{
						list.Add(item);
					}
				}
			}
		}
		return BattleAssistHelper._0024wDb(_1, list, out _1);
	}

	public int _0024rXC(ControllerId _1)
	{
		BattleCamp battleCamp = ControllerIdHelper._0024Beb(_1);
		List<int> list;
		switch (battleCamp)
		{
		case BattleCamp.Attack:
			list = _0024YU;
			break;
		case BattleCamp.Defend:
			list = _0024zU;
			break;
		default:
			return 0;
		}
		foreach (int item in list)
		{
			ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(item);
			if (configDataBattleAssistInfo != null && configDataBattleAssistInfo.AssistType == BattleAssistType.BattleAssistType_PlayerAssist && _0024QXC(battleCamp, item, out var _, out var _))
			{
				return item;
			}
		}
		return 0;
	}

	public List<IBufProvider> _0024RXC(BattleActorChar _1)
	{
		BattleTeamBase battleTeamBase = _1._0024KbC();
		if (battleTeamBase == null)
		{
			return EnumerableEmptyRefs.EmptyBufProvidersList;
		}
		BattleCamp battleCamp = battleTeamBase._0024QHA();
		List<int> list = _0024oXC(battleCamp);
		List<IBufProvider> list2 = null;
		foreach (int item in list)
		{
			BattleAssistBufProvider battleAssistBufProvider = _0024JwA(_1, item);
			if (battleAssistBufProvider != null)
			{
				if (list2 == null)
				{
					list2 = new List<IBufProvider>();
				}
				list2.Add(battleAssistBufProvider);
			}
		}
		if (list2 == null)
		{
			return EnumerableEmptyRefs.EmptyBufProvidersList;
		}
		return list2;
	}

	private BattleAssistBufProvider _0024JwA(BattleActorChar _1, int _1)
	{
		ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(_1);
		if (configDataBattleAssistInfo == null)
		{
			return null;
		}
		if (!_0024Bv(configDataBattleAssistInfo, _1))
		{
			return null;
		}
		BattleCamp battleCamp = _1._0024KbC()._0024QHA();
		if (configDataBattleAssistInfo.AssistType == BattleAssistType.BattleAssistType_SixXuanXu && battleCamp == BattleCamp.Attack && !m_owner._0024RyC()._0024nuC(_1))
		{
			return null;
		}
		if (!_0024QXC(battleCamp, _1, out var _, out var _))
		{
			return null;
		}
		return new BattleAssistBufProvider(_1, _1);
	}

	public void _0024sXC(BattleCamp _1, List<int> _1, bool _1)
	{
		foreach (int item in _1)
		{
			switch (_1)
			{
			case BattleCamp.Attack:
				if (!_0024YU.Contains(item))
				{
					_0024YU.Add(item);
					_0024YU.Sort();
				}
				break;
			case BattleCamp.Defend:
				if (!_0024zU.Contains(item))
				{
					_0024zU.Add(item);
					_0024zU.Sort();
				}
				break;
			}
			if (_1)
			{
				_0024Av._0024ywC(_1, item);
			}
		}
	}

	public void _0024SXC(BattleTeamBase _1, int _1)
	{
		switch (_1._0024QHA())
		{
		case BattleCamp.Attack:
			if (!_0024YU.Contains(_1))
			{
				_0024YU.Add(_1);
				_0024YU.Sort();
			}
			break;
		case BattleCamp.Defend:
			if (!_0024zU.Contains(_1))
			{
				_0024zU.Add(_1);
				_0024zU.Sort();
			}
			break;
		default:
			return;
		}
		foreach (BattleActorBase item in _1._0024MHA())
		{
			if (item is BattleActorChar battleActorChar)
			{
				BattleAssistBufProvider battleAssistBufProvider = _0024JwA(battleActorChar, _1);
				if (battleAssistBufProvider != null)
				{
					battleActorChar._0024RcC(battleAssistBufProvider);
				}
			}
		}
	}

	public void _0024tXC(BattleTeamBase _1, int _1)
	{
		bool flag = false;
		switch (_1._0024QHA())
		{
		case BattleCamp.Attack:
			if (_0024YU.Contains(_1))
			{
				flag = true;
				_0024YU.Remove(_1);
				_0024YU.Sort();
			}
			break;
		case BattleCamp.Defend:
			if (_0024zU.Contains(_1))
			{
				flag = true;
				_0024zU.Remove(_1);
				_0024zU.Sort();
			}
			break;
		}
		if (!flag)
		{
			return;
		}
		foreach (BattleActorBase item in _1._0024MHA())
		{
			item?._0024scC(BufSrcType.BattleAssist, _1);
		}
	}

	private bool _0024kwA()
	{
		if (m_owner._0024Qzc() == BattleType.BattleType_EightDiagram)
		{
			return false;
		}
		return true;
	}
}
