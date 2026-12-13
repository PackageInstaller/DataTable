using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleCompAssist : BattleCompBase, IBattleCompAssist, IBattleCompBase, IBattleAssist
{
	private readonly List<int> _0024cv = new List<int>();

	private readonly List<int> _0024Cv = new List<int>();

	private IBattleCompActorContainer _0024dv;

	private IBattleCompFormationSetupBase _0024Dv;

	private IBattleCompRecord _0024ev;

	[CompilerGenerated]
	private Action<ControllerId, int> _0024Ev;

	private Func<ConfigDataBattleAssistInfo, BattleActorChar, bool> _0024fv = (ConfigDataBattleAssistInfo configDataBattleAssistInfo, BattleActorChar battleActorChar) => ((configDataBattleAssistInfo.AssistType != BattleAssistType.BattleAssistType_PlayerAssist && configDataBattleAssistInfo.AssistType != BattleAssistType.BattleAssistType_FaBaoAssist) || (battleActorChar._0024gFC() != BattleTeamType.TeamANpc && battleActorChar._0024gFC() != BattleTeamType.TeamBNpc && battleActorChar._0024gFC() != BattleTeamType.Env && battleActorChar._0024ZfC() != BattleActorSourceType.Init && (battleActorChar._0024jIC() || battleActorChar._0024ZfC() != BattleActorSourceType.Summon || battleActorChar.MasterID > 0))) ? true : false;

	public event Action<ControllerId, int> EventOnSetBattleAssist
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, int> action = _0024Ev;
			Action<ControllerId, int> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int> value2 = (Action<ControllerId, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Ev, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, int> action = _0024Ev;
			Action<ControllerId, int> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int> value2 = (Action<ControllerId, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Ev, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public BattleCompAssist(IBattleCompOwner _1, List<int> _1 = null, List<int> _1 = null)
		: base(_1)
	{
		if (_1 != null)
		{
			_0024cv.AddRange(_1);
		}
		if (_1 != null)
		{
			_0024Cv.AddRange(_1);
		}
	}

	public override bool _0024BDC()
	{
		if (!base._0024BDC())
		{
			return false;
		}
		_0024dv = m_owner._0024rCd();
		_0024Dv = m_owner._0024RCd();
		_0024ev = m_owner._0024vCd();
		foreach (int item in _0024cv)
		{
			_0024ev._0024abd(BattleCamp.Attack, item);
		}
		foreach (int item2 in _0024Cv)
		{
			_0024ev._0024abd(BattleCamp.Defend, item2);
		}
		return true;
	}

	public override bool _0024iUC()
	{
		if (!base._0024iUC())
		{
			return false;
		}
		if (m_compBasicCtx._0024dDC().AttackBatteAssistId != 0)
		{
			_0024cv.Add(m_compBasicCtx._0024dDC().AttackBatteAssistId);
		}
		if (m_compBasicCtx._0024dDC().DefendBatteAssistId != 0)
		{
			_0024Cv.Add(m_compBasicCtx._0024dDC().DefendBatteAssistId);
		}
		_0024cv.Sort();
		_0024Cv.Sort();
		m_owner._0024wCd()._0024EBd((BattleTeamPlayer battleTeamPlayer) =>
		{
			BattleCamp battleCamp = battleTeamPlayer._0024NHA();
			int num = _0024Qcd(battleCamp);
			if (num > 0 && !_0024Scd(battleCamp, num, out var _, out var _))
			{
				_0024scd(battleCamp, num);
			}
		});
		return true;
	}

	protected void _0024KwA(BattleTeamPlayer _1)
	{
		BattleCamp battleCamp = _1._0024NHA();
		int num = _0024Qcd(battleCamp);
		if (num > 0 && !_0024Scd(battleCamp, num, out var _, out var _))
		{
			_0024scd(battleCamp, num);
		}
	}

	public List<int> _0024qcd(BattleCamp _1)
	{
		List<int> list = new List<int>();
		switch (_1)
		{
		case BattleCamp.Attack:
			list.AddRange(_0024cv);
			break;
		case BattleCamp.Defend:
			list.AddRange(_0024Cv);
			break;
		}
		return list;
	}

	public int _0024Qcd(BattleCamp _1)
	{
		foreach (int item in _0024qcd(_1))
		{
			ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(item);
			if (configDataBattleAssistInfo != null && configDataBattleAssistInfo.AssistType == BattleAssistType.BattleAssistType_PlayerAssist)
			{
				return item;
			}
		}
		return 0;
	}

	public bool _0024rcd(BattleCamp _1, int _1, ControllerId _1, out int _1)
	{
		_1 = 0;
		ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(_1);
		if (configDataBattleAssistInfo == null)
		{
			_1 = -33;
			return false;
		}
		if (_0024qcd(_1).Contains(_1))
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

	public bool _0024Rcd(ControllerId _1, int _1, out int _1)
	{
		if (_0024Dv._0024FXC())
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
		BattleCamp battleCamp = ControllerIdHelper._0024deb(_1);
		List<int> list = _0024qcd(battleCamp);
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
		foreach (BattleActorChar item in _0024dv._0024qUC())
		{
			if (!item._0024jIC() || (item._0024gFC() != BattleTeamType.TeamA && item._0024gFC() != BattleTeamType.TeamB && item._0024gFC() != BattleTeamType.TeamC))
			{
				continue;
			}
			if (_0024LwA())
			{
				if (item._0024wJC().Contains(_1))
				{
					flag = true;
					break;
				}
			}
			else if (configDataBattleAssistInfo.EyeCharacter == item._0024MIC())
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
				_0024scd(battleCamp, item2);
			}
		}
		switch (battleCamp)
		{
		case BattleCamp.Attack:
			_0024cv.Add(_1);
			_0024cv.Sort();
			break;
		case BattleCamp.Defend:
			_0024Cv.Add(_1);
			_0024Cv.Sort();
			break;
		}
		_0024ev._0024abd(battleCamp, _1);
		if (_0024Ev != null)
		{
			_0024Ev(_1, _1);
		}
		return true;
	}

	public bool _0024scd(BattleCamp _1, int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(_1) == null)
		{
			return false;
		}
		switch (_1)
		{
		case BattleCamp.Attack:
			if (!_0024cv.Contains(_1))
			{
				return false;
			}
			_0024cv.Remove(_1);
			break;
		case BattleCamp.Defend:
			if (!_0024Cv.Contains(_1))
			{
				return false;
			}
			_0024Cv.Remove(_1);
			break;
		}
		_0024ev._0024Abd(_1, _1);
		return false;
	}

	public bool _0024Scd(BattleCamp _1, int _1, out int _1, out List<int> _1)
	{
		_1 = 0;
		_1 = new List<int>();
		List<CharAssistUint> list = new List<CharAssistUint>();
		if (ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(_1).AssistType == BattleAssistType.BattleAssistType_PlayerAssist)
		{
			foreach (ControllerId item2 in _0024Dv._0024bXC(_1))
			{
				foreach (int item3 in _0024Dv._0024SxC(item2))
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
		return BattleAssistHelper._0024XDb(_1, list, out _1);
	}

	public int _0024tcd(ControllerId _1)
	{
		BattleCamp battleCamp = ControllerIdHelper._0024deb(_1);
		List<int> list;
		switch (battleCamp)
		{
		case BattleCamp.Attack:
			list = _0024cv;
			break;
		case BattleCamp.Defend:
			list = _0024Cv;
			break;
		default:
			return 0;
		}
		foreach (int item in list)
		{
			ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(item);
			if (configDataBattleAssistInfo != null && configDataBattleAssistInfo.AssistType == BattleAssistType.BattleAssistType_PlayerAssist && _0024Scd(battleCamp, item, out var _, out var _))
			{
				return item;
			}
		}
		return 0;
	}

	public List<IBufProvider> _0024Tcd(BattleActorChar _1)
	{
		BattleTeamBase battleTeamBase = _1._0024GFC();
		if (battleTeamBase == null)
		{
			return EnumerableEmptyRefs.EmptyBufProvidersList;
		}
		BattleCamp battleCamp = battleTeamBase._0024NHA();
		List<int> list = _0024qcd(battleCamp);
		List<IBufProvider> list2 = null;
		foreach (int item in list)
		{
			BattleAssistBufProvider battleAssistBufProvider = _0024lwA(_1, item);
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

	private BattleAssistBufProvider _0024lwA(BattleActorChar _1, int _1)
	{
		ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(_1);
		if (configDataBattleAssistInfo == null)
		{
			return null;
		}
		if (!_0024fv(configDataBattleAssistInfo, _1))
		{
			return null;
		}
		BattleCamp battleCamp = _1._0024GFC()._0024NHA();
		if (configDataBattleAssistInfo.AssistType == BattleAssistType.BattleAssistType_SixXuanXu && battleCamp == BattleCamp.Attack && !m_owner._0024TCd()._0024pYC(_1))
		{
			return null;
		}
		if (!_0024Scd(battleCamp, _1, out var _, out var _))
		{
			return null;
		}
		return new BattleAssistBufProvider(_1, _1);
	}

	public void _0024ucd(BattleCamp _1, List<int> _1, bool _1)
	{
		foreach (int item in _1)
		{
			switch (_1)
			{
			case BattleCamp.Attack:
				if (!_0024cv.Contains(item))
				{
					_0024cv.Add(item);
					_0024cv.Sort();
				}
				break;
			case BattleCamp.Defend:
				if (!_0024Cv.Contains(item))
				{
					_0024Cv.Add(item);
					_0024Cv.Sort();
				}
				break;
			}
			if (_1)
			{
				_0024ev._0024abd(_1, item);
			}
		}
	}

	public void _0024Ucd(BattleTeamBase _1, int _1)
	{
		switch (_1._0024NHA())
		{
		case BattleCamp.Attack:
			if (!_0024cv.Contains(_1))
			{
				_0024cv.Add(_1);
				_0024cv.Sort();
			}
			break;
		case BattleCamp.Defend:
			if (!_0024Cv.Contains(_1))
			{
				_0024Cv.Add(_1);
				_0024Cv.Sort();
			}
			break;
		default:
			return;
		}
		foreach (BattleActorBase item in _1._0024JHA())
		{
			if (item is BattleActorChar battleActorChar)
			{
				BattleAssistBufProvider battleAssistBufProvider = _0024lwA(battleActorChar, _1);
				if (battleAssistBufProvider != null)
				{
					battleActorChar._0024nGC(battleAssistBufProvider);
				}
			}
		}
	}

	public void _0024vcd(BattleTeamBase _1, int _1)
	{
		bool flag = false;
		switch (_1._0024NHA())
		{
		case BattleCamp.Attack:
			if (_0024cv.Contains(_1))
			{
				flag = true;
				_0024cv.Remove(_1);
				_0024cv.Sort();
			}
			break;
		case BattleCamp.Defend:
			if (_0024Cv.Contains(_1))
			{
				flag = true;
				_0024Cv.Remove(_1);
				_0024Cv.Sort();
			}
			break;
		}
		if (!flag)
		{
			return;
		}
		foreach (BattleActorBase item in _1._0024JHA())
		{
			item?._0024NGC(BufSrcType.BattleAssist, _1);
		}
	}

	private bool _0024LwA()
	{
		if (m_owner._0024MDC() == BattleType.BattleType_EightDiagram)
		{
			return false;
		}
		return true;
	}
}
