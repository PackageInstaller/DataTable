using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleCompAssist : BattleCompBase, IBattleCompAssist, IBattleCompBase, IBattleAssist
{
	private readonly List<int> _0024Nv = new List<int>();

	private readonly List<int> _0024ov = new List<int>();

	private IBattleCompActorContainer _0024Ov;

	private IBattleCompFormationSetupBase _0024pv;

	private IBattleCompRecord _0024Pv;

	[CompilerGenerated]
	private Action<ControllerId, int> _0024qv;

	private Func<ConfigDataBattleAssistInfo, BattleActorChar, bool> _0024Qv = (ConfigDataBattleAssistInfo configDataBattleAssistInfo, BattleActorChar battleActorChar) => ((configDataBattleAssistInfo.AssistType != BattleAssistType.BattleAssistType_PlayerAssist && configDataBattleAssistInfo.AssistType != BattleAssistType.BattleAssistType_FaBaoAssist) || (battleActorChar._0024BGC() != BattleTeamType.TeamANpc && battleActorChar._0024BGC() != BattleTeamType.TeamBNpc && battleActorChar._0024BGC() != BattleTeamType.Env && battleActorChar._0024vgC() != BattleActorSourceType.Init && (battleActorChar._0024fJC() || battleActorChar._0024vgC() != BattleActorSourceType.Summon || battleActorChar.MasterID > 0))) ? true : false;

	public event Action<ControllerId, int> EventOnSetBattleAssist
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, int> action = _0024qv;
			Action<ControllerId, int> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int> value2 = (Action<ControllerId, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024qv, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, int> action = _0024qv;
			Action<ControllerId, int> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int> value2 = (Action<ControllerId, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024qv, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public BattleCompAssist(IBattleCompOwner p1, List<int> p2 = null, List<int> p3 = null)
		: base(p1)
	{
		if (p2 != null)
		{
			_0024Nv.AddRange(p2);
		}
		if (p3 != null)
		{
			_0024ov.AddRange(p3);
		}
	}

	public override bool _0024WeC()
	{
		if (!base._0024WeC())
		{
			return false;
		}
		_0024Ov = m_owner._0024tDd();
		_0024pv = m_owner._0024TDd();
		_0024Pv = m_owner._0024xDd();
		foreach (int item in _0024Nv)
		{
			_0024Pv._0024bcd(BattleCamp.Attack, item);
		}
		foreach (int item2 in _0024ov)
		{
			_0024Pv._0024bcd(BattleCamp.Defend, item2);
		}
		return true;
	}

	public override bool _0024IVC()
	{
		if (!base._0024IVC())
		{
			return false;
		}
		if (m_compBasicCtx._0024yeC().AttackBatteAssistId != 0)
		{
			_0024Nv.Add(m_compBasicCtx._0024yeC().AttackBatteAssistId);
		}
		if (m_compBasicCtx._0024yeC().DefendBatteAssistId != 0)
		{
			_0024ov.Add(m_compBasicCtx._0024yeC().DefendBatteAssistId);
		}
		_0024Nv.Sort();
		_0024ov.Sort();
		m_owner._0024yDd()._0024FCd((BattleTeamPlayer p1) =>
		{
			BattleCamp p2 = p1._0024ciA();
			int num = _0024Rdd(p2);
			if (num > 0 && !_0024Tdd(p2, num, out var _, out var _))
			{
				_0024tdd(p2, num);
			}
		});
		return true;
	}

	protected void _0024EWA(BattleTeamPlayer p1)
	{
		BattleCamp p2 = p1._0024ciA();
		int num = _0024Rdd(p2);
		if (num > 0 && !_0024Tdd(p2, num, out var _, out var _))
		{
			_0024tdd(p2, num);
		}
	}

	public List<int> _0024rdd(BattleCamp p1)
	{
		List<int> list = new List<int>();
		switch (p1)
		{
		case BattleCamp.Attack:
			list.AddRange(_0024Nv);
			break;
		case BattleCamp.Defend:
			list.AddRange(_0024ov);
			break;
		}
		return list;
	}

	public int _0024Rdd(BattleCamp p1)
	{
		foreach (int item in _0024rdd(p1))
		{
			ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(item);
			if (configDataBattleAssistInfo != null && configDataBattleAssistInfo.AssistType == BattleAssistType.BattleAssistType_PlayerAssist)
			{
				return item;
			}
		}
		return 0;
	}

	public bool _0024sdd(BattleCamp p1, int p2, ControllerId p3, out int p4)
	{
		p4 = 0;
		ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(p2);
		if (configDataBattleAssistInfo == null)
		{
			p4 = -33;
			return false;
		}
		if (_0024rdd(p1).Contains(p2))
		{
			return true;
		}
		if (configDataBattleAssistInfo.AssistType == BattleAssistType.BattleAssistType_PlayerAssist && p3 != ControllerId.ControllerId_AttackPlayer0 && p3 != ControllerId.ControllerId_DefendPlayer0)
		{
			p4 = 1050;
			return false;
		}
		p4 = 0;
		return true;
	}

	public bool _0024Sdd(ControllerId p1, int p2, out int p3)
	{
		if (_0024pv._0024gYC())
		{
			p3 = 1046;
			return false;
		}
		p3 = 0;
		ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(p2);
		if (configDataBattleAssistInfo == null)
		{
			p3 = -33;
			return false;
		}
		BattleCamp battleCamp = ControllerIdHelper._0024IEb(p1);
		List<int> list = _0024rdd(battleCamp);
		if (list.Contains(p2))
		{
			return true;
		}
		if (configDataBattleAssistInfo.AssistType != BattleAssistType.BattleAssistType_PlayerAssist)
		{
			p3 = 1052;
			return false;
		}
		if (p1 != ControllerId.ControllerId_AttackPlayer0 && p1 != ControllerId.ControllerId_DefendPlayer0)
		{
			p3 = 1050;
			return false;
		}
		bool flag = false;
		foreach (BattleActorChar item in _0024Ov._0024QVC())
		{
			if (!item._0024fJC() || (item._0024BGC() != BattleTeamType.TeamA && item._0024BGC() != BattleTeamType.TeamB && item._0024BGC() != BattleTeamType.TeamC))
			{
				continue;
			}
			if (_0024FWA())
			{
				if (item._0024TKC().Contains(p2))
				{
					flag = true;
					break;
				}
			}
			else if (configDataBattleAssistInfo.EyeCharacter == item._0024IJC())
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			p3 = 1068;
			return false;
		}
		foreach (int item2 in list)
		{
			if (ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(item2).AssistType == BattleAssistType.BattleAssistType_PlayerAssist)
			{
				_0024tdd(battleCamp, item2);
			}
		}
		switch (battleCamp)
		{
		case BattleCamp.Attack:
			_0024Nv.Add(p2);
			_0024Nv.Sort();
			break;
		case BattleCamp.Defend:
			_0024ov.Add(p2);
			_0024ov.Sort();
			break;
		}
		_0024Pv._0024bcd(battleCamp, p2);
		if (_0024qv != null)
		{
			_0024qv(p1, p2);
		}
		return true;
	}

	public bool _0024tdd(BattleCamp p1, int p2)
	{
		if (ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(p2) == null)
		{
			return false;
		}
		switch (p1)
		{
		case BattleCamp.Attack:
			if (!_0024Nv.Contains(p2))
			{
				return false;
			}
			_0024Nv.Remove(p2);
			break;
		case BattleCamp.Defend:
			if (!_0024ov.Contains(p2))
			{
				return false;
			}
			_0024ov.Remove(p2);
			break;
		}
		_0024Pv._0024Bcd(p1, p2);
		return false;
	}

	public bool _0024Tdd(BattleCamp p1, int p2, out int p3, out List<int> p4)
	{
		p3 = 0;
		p4 = new List<int>();
		List<CharAssistUint> list = new List<CharAssistUint>();
		if (ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(p2).AssistType == BattleAssistType.BattleAssistType_PlayerAssist)
		{
			foreach (ControllerId item2 in _0024pv._0024BYC(p1))
			{
				foreach (int item3 in _0024pv._0024tyC(item2))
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
		return BattleAssistHelper._0024dEb(p2, list, out p4);
	}

	public int _0024udd(ControllerId p1)
	{
		BattleCamp battleCamp = ControllerIdHelper._0024IEb(p1);
		List<int> list;
		switch (battleCamp)
		{
		case BattleCamp.Attack:
			list = _0024Nv;
			break;
		case BattleCamp.Defend:
			list = _0024ov;
			break;
		default:
			return 0;
		}
		foreach (int item in list)
		{
			ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(item);
			if (configDataBattleAssistInfo != null && configDataBattleAssistInfo.AssistType == BattleAssistType.BattleAssistType_PlayerAssist && _0024Tdd(battleCamp, item, out var _, out var _))
			{
				return item;
			}
		}
		return 0;
	}

	public List<IBufProvider> _0024Udd(BattleActorChar p1)
	{
		BattleTeamBase battleTeamBase = p1._0024cGC();
		if (battleTeamBase == null)
		{
			return EnumerableEmptyRefs.EmptyBufProvidersList;
		}
		BattleCamp p2 = battleTeamBase._0024ciA();
		List<int> list = _0024rdd(p2);
		List<IBufProvider> list2 = null;
		foreach (int item in list)
		{
			BattleAssistBufProvider battleAssistBufProvider = _0024fWA(p1, item);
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

	private BattleAssistBufProvider _0024fWA(BattleActorChar p1, int p2)
	{
		ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(p2);
		if (configDataBattleAssistInfo == null)
		{
			return null;
		}
		if (!_0024Qv(configDataBattleAssistInfo, p1))
		{
			return null;
		}
		BattleCamp battleCamp = p1._0024cGC()._0024ciA();
		if (configDataBattleAssistInfo.AssistType == BattleAssistType.BattleAssistType_SixXuanXu && battleCamp == BattleCamp.Attack && !m_owner._0024VDd()._0024qZC(p1))
		{
			return null;
		}
		if (!_0024Tdd(battleCamp, p2, out var _, out var _))
		{
			return null;
		}
		return new BattleAssistBufProvider(p2, p1);
	}

	public void _0024vdd(BattleCamp p1, List<int> p2, bool p3)
	{
		foreach (int item in p2)
		{
			switch (p1)
			{
			case BattleCamp.Attack:
				if (!_0024Nv.Contains(item))
				{
					_0024Nv.Add(item);
					_0024Nv.Sort();
				}
				break;
			case BattleCamp.Defend:
				if (!_0024ov.Contains(item))
				{
					_0024ov.Add(item);
					_0024ov.Sort();
				}
				break;
			}
			if (p3)
			{
				_0024Pv._0024bcd(p1, item);
			}
		}
	}

	public bool _0024Vdd(BattleCamp p1, int p2)
	{
		List<int> list = p1 switch
		{
			BattleCamp.Defend => _0024ov, 
			BattleCamp.Attack => _0024Nv, 
			_ => null, 
		};
		if (list == null || list.Contains(p2) || ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(p2) == null)
		{
			return false;
		}
		list.Add(p2);
		list.Sort();
		foreach (BattleActorChar item in _0024Ov._0024rVC(p1: true).ToList())
		{
			if (item._0024Di() && item._0024cGC() != null && item._0024cGC()._0024ciA() == p1)
			{
				BattleAssistBufProvider battleAssistBufProvider = _0024fWA(item, p2);
				if (battleAssistBufProvider != null)
				{
					item._0024jHC(battleAssistBufProvider);
				}
			}
		}
		return true;
	}

	public bool _0024wdd(BattleCamp p1, int p2)
	{
		List<int> list = p1 switch
		{
			BattleCamp.Defend => _0024ov, 
			BattleCamp.Attack => _0024Nv, 
			_ => null, 
		};
		if (list == null || !list.Remove(p2))
		{
			return false;
		}
		foreach (BattleActorChar item in _0024Ov._0024rVC(p1: true).ToList())
		{
			if (item._0024cGC() != null && item._0024cGC()._0024ciA() == p1)
			{
				item._0024JHC(BufSrcType.BattleAssist, p2);
			}
		}
		return true;
	}

	public void _0024Wdd(BattleTeamBase p1, int p2)
	{
		switch (p1._0024ciA())
		{
		case BattleCamp.Attack:
			if (!_0024Nv.Contains(p2))
			{
				_0024Nv.Add(p2);
				_0024Nv.Sort();
			}
			break;
		case BattleCamp.Defend:
			if (!_0024ov.Contains(p2))
			{
				_0024ov.Add(p2);
				_0024ov.Sort();
			}
			break;
		default:
			return;
		}
		foreach (BattleActorBase item in p1._0024yHA())
		{
			if (item is BattleActorChar battleActorChar)
			{
				BattleAssistBufProvider battleAssistBufProvider = _0024fWA(battleActorChar, p2);
				if (battleAssistBufProvider != null)
				{
					battleActorChar._0024jHC(battleAssistBufProvider);
				}
			}
		}
	}

	public void _0024xdd(BattleTeamBase p1, int p2)
	{
		bool flag = false;
		switch (p1._0024ciA())
		{
		case BattleCamp.Attack:
			if (_0024Nv.Contains(p2))
			{
				flag = true;
				_0024Nv.Remove(p2);
				_0024Nv.Sort();
			}
			break;
		case BattleCamp.Defend:
			if (_0024ov.Contains(p2))
			{
				flag = true;
				_0024ov.Remove(p2);
				_0024ov.Sort();
			}
			break;
		}
		if (!flag)
		{
			return;
		}
		foreach (BattleActorBase item in p1._0024yHA())
		{
			item?._0024JHC(BufSrcType.BattleAssist, p2);
		}
	}

	private bool _0024FWA()
	{
		if (m_owner._0024HEC() == BattleType.BattleType_EightDiagram)
		{
			return false;
		}
		return true;
	}
}
