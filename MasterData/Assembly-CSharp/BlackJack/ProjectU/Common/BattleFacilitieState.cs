using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleFacilitieState
{
	private bool _0024BO;

	private int _0024cO = -1;

	private BattleActorFacilitie _0024CO;

	private ConfigDataFacilitieStateInfo _0024dO;

	private Dictionary<BattleActorChar, int> _0024DO = new Dictionary<BattleActorChar, int>();

	private int _0024eO;

	private Dictionary<BattleActorChar, bool> _0024EO = new Dictionary<BattleActorChar, bool>();

	public ConfigDataFacilitieStateInfo Config => _0024dO;

	public bool IsTriggerMaxTime
	{
		get
		{
			if (_0024dO.TriggerCount > 0)
			{
				return _0024cO <= 0;
			}
			return false;
		}
	}

	public int AuraBufId => _0024dO.FluenceBufId;

	public int RangeScopeExtend => _0024dO.FluenceScope;

	public int RangeScopeExtendByBufRangeToForm => _0024dO.FluenceScopeByBufRangeToForm;

	public BattleFacilitieState(ConfigDataFacilitieStateInfo p1, BattleActorFacilitie p2)
	{
		_0024dO = p1;
		_0024CO = p2;
		if (_0024dO.TriggerCount > 0)
		{
			_0024cO = Math.Max(1, _0024dO.TriggerCount);
		}
	}

	public void _0024RcA()
	{
		for (int i = 0; i < Config.BuffList.Count; i++)
		{
			_0024CO._0024AHC(Config.BuffList.get_Item(i), 1, -1, BufSrcType.None, null, null, null, null);
		}
		foreach (BattleGrid occupyGrid in _0024CO.OccupyGrids)
		{
			_0024XcA(occupyGrid);
		}
		if (_0024dO.TriggerCount > 0)
		{
			_0024cO = Math.Max(1, _0024dO.TriggerCount);
		}
		_0024BO = false;
	}

	public void _0024scA()
	{
		_0024YcA();
	}

	public bool _0024ScA(BattleActorChar p1)
	{
		if (!((BattleBase)((IBattleActorCompOwner)p1)._0024OtC())._0024WWA())
		{
			return false;
		}
		if (_0024BO)
		{
			return false;
		}
		if (p1._0024iGC() || p1._0024kkC())
		{
			return false;
		}
		if (Config.ValidCamp.Count > 0 && !Config.ValidCamp.Contains((int)p1._0024BGC()))
		{
			return false;
		}
		if (Config.ValidSign.Count > 0 && !Config.ValidSign.Contains((int)p1._0024XgC()))
		{
			return false;
		}
		if (Config.ValidTarget > 0 && !ActorBufTargetFilter._0024vx(_0024CO, p1, Config.ValidTarget, null))
		{
			return false;
		}
		return true;
	}

	public bool _0024tcA(BattleActorChar p1)
	{
		if (!((BattleBase)((IBattleActorCompOwner)p1)._0024OtC())._0024WWA())
		{
			return false;
		}
		if (_0024BO)
		{
			return false;
		}
		if (Config.ValidCamp.Count > 0 && !Config.ValidCamp.Contains((int)p1._0024BGC()))
		{
			return false;
		}
		if (Config.ValidSign.Count > 0 && !Config.ValidSign.Contains((int)p1._0024XgC()))
		{
			return false;
		}
		if (Config.ValidFluenceTarget > 0 && !ActorBufTargetFilter._0024vx(_0024CO, p1, Config.ValidFluenceTarget, null))
		{
			return false;
		}
		return true;
	}

	public void _0024TcA(BattleActorChar p1, bool p2)
	{
		if (!_0024ScA(p1))
		{
			return;
		}
		if (p2)
		{
			if (_0024dO.TriggerFuncTp == TriggerFuncType.TriggerFuncType_StayImm || _0024dO.TriggerFuncTp == TriggerFuncType.TriggerFuncType_Enter)
			{
				_0024wcA(p1);
				if (IsTriggerMaxTime)
				{
					_0024VcA();
				}
			}
		}
		else if (_0024dO.TriggerFuncTp == TriggerFuncType.TriggerFuncType_Enter)
		{
			_0024wcA(p1);
			if (IsTriggerMaxTime)
			{
				_0024VcA();
			}
		}
	}

	public void _0024ucA(BattleActorChar p1, bool p2)
	{
		if (!_0024tcA(p1))
		{
			return;
		}
		if (p2)
		{
			if (_0024dO.TriggerFuncTp == TriggerFuncType.TriggerFuncType_StayImm || _0024dO.TriggerFuncTp == TriggerFuncType.TriggerFuncType_Enter)
			{
				_0024wcA(p1);
				if (IsTriggerMaxTime)
				{
					_0024VcA();
				}
			}
		}
		else if (_0024dO.TriggerFuncTp == TriggerFuncType.TriggerFuncType_Enter)
		{
			_0024wcA(p1);
			if (IsTriggerMaxTime)
			{
				_0024VcA();
			}
		}
	}

	public void _0024UcA()
	{
		if (_0024dO.TriggerFuncTp == TriggerFuncType.TriggerFuncType_UnoccupyImm)
		{
			_0024VcA();
		}
	}

	public void _0024vcA()
	{
		_0024EO.Clear();
		if (_0024dO.TriggerFuncTp == TriggerFuncType.TriggerFuncType_Stay)
		{
			foreach (BattleActorChar item in _0024CO._0024zBA())
			{
				if (_0024ScA(item) && _0024wcA(item))
				{
					_0024EO.Add(item, value: true);
				}
			}
			foreach (BattleActorChar item2 in _0024CO._0024ZBA())
			{
				if (_0024tcA(item2) && !_0024EO.ContainsKey(item2) && _0024wcA(item2))
				{
					_0024EO.Add(item2, value: true);
				}
			}
		}
		if (_0024EO.Count > 0 && IsTriggerMaxTime)
		{
			_0024VcA();
		}
	}

	private void _0024VcA()
	{
		if (_0024dO.TriggerToState > 0)
		{
			_0024CO._0024wBA(_0024dO.TriggerToState);
		}
		else if (_0024dO.TriggerToState < 0)
		{
			_0024CO._0024KkC();
			_0024CO._0024xab(_0024CO, DeadType.DeadType_Normal, p4: false, 0, 0);
			_0024CO._0024xab(_0024CO, DeadType.DeadType_Normal, p4: true, 0, 0);
			BattleEventFacilitieTrigger p = new BattleEventFacilitieTrigger(_0024CO._0024IJC(), _0024CO._0024wgC(), _0024dO.TriggerToState);
			((IBattleActorCompOwner)_0024CO)._0024OtC()._0024tgd(p);
		}
	}

	public bool _0024wcA(BattleActorChar p1)
	{
		if (IsTriggerMaxTime)
		{
			return false;
		}
		_0024BO = true;
		if (_0024dO.TriggerCamp && _0024CO._0024BGC() != p1._0024BGC())
		{
			BattleTeamBase battleTeamBase = ((IBattleCompOwner)(BattleBase)((IBattleActorCompOwner)_0024CO)._0024OtC())._0024tDd()._0024GwC(0, p1._0024BGC(), p3: true);
			if (battleTeamBase != null)
			{
				_0024CO._0024ii(battleTeamBase);
			}
		}
		_0024CO._0024CcA(p1._0024GGC());
		if (_0024dO.TriggerCount > 0)
		{
			_0024cO--;
		}
		_0024BO = false;
		return true;
	}

	public bool _0024WcA(BattleActorChar p1, bool p2 = false)
	{
		bool result = false;
		if (p1 != null)
		{
			if (!_0024ScA(p1))
			{
				return false;
			}
			if (!p2)
			{
				result = _0024wcA(p1);
			}
		}
		if (p2)
		{
			_0024VcA();
		}
		else if (IsTriggerMaxTime)
		{
			_0024VcA();
		}
		return result;
	}

	public void _0024xcA(bool p1)
	{
		if (p1)
		{
			ActorSkillNormalAttackBase actorSkillNormalAttackBase = _0024CO._0024MJC();
			if (actorSkillNormalAttackBase == null)
			{
				return;
			}
			BattleGrid battleGrid = _0024CO._0024oGC();
			if (actorSkillNormalAttackBase._0024muC(battleGrid, battleGrid).Count == 0)
			{
				return;
			}
		}
		_0024wcA(_0024CO);
		if (IsTriggerMaxTime)
		{
			_0024VcA();
		}
	}

	public void _0024XcA(BattleGrid p1)
	{
		if (_0024dO.GridModify >= 0 && Enum.IsDefined(typeof(GridType), _0024dO.GridModify))
		{
			p1._0024eH((GridType)_0024dO.GridModify, p2: false, _0024CO._0024BGC(), _0024CO);
		}
		else
		{
			p1._0024EH();
		}
	}

	public void _0024ycA(List<BattleGrid> p1)
	{
		_0024eO++;
		for (int i = 0; i < p1.Count; i++)
		{
			BattleActorChar battleActorChar = p1.get_Item(i)._0024JH();
			if (battleActorChar != null && _0024tcA(battleActorChar))
			{
				int value = 0;
				if (_0024DO.TryGetValue(battleActorChar, out value))
				{
					_0024DO.set_Item(battleActorChar, _0024eO);
				}
				else
				{
					_0024DO.Add(battleActorChar, _0024eO);
				}
			}
		}
		List<KeyValuePair<BattleActorChar, int>> list = _0024DO.ToList();
		list.Sort((KeyValuePair<BattleActorChar, int> keyValuePair, KeyValuePair<BattleActorChar, int> keyValuePair2) => keyValuePair.Key._0024wgC() - keyValuePair.Key._0024wgC());
		for (int num = 0; num < list.Count; num++)
		{
			if (list.get_Item(num).Value < _0024eO)
			{
				ActorBufBase actorBufBase = list.get_Item(num).Key._0024Qi(_0024CO);
				if (actorBufBase != null)
				{
					list.get_Item(num).Key._0024bHC(actorBufBase);
				}
				_0024DO.Remove(list.get_Item(num).Key);
			}
			else
			{
				BattleActorChar key = list.get_Item(num).Key;
				if (key._0024Qi(_0024CO) == null)
				{
					key._0024AHC(AuraBufId, 1, -1, BufSrcType.FacilityApply, _0024CO, null, null, null);
				}
			}
		}
	}

	private void _0024YcA()
	{
		List<BattleActorChar> list = _0024DO.Keys.ToList();
		list.Sort((BattleActorChar p1, BattleActorChar p2) => p1._0024wgC() - p2._0024wgC());
		foreach (BattleActorChar item in list)
		{
			ActorBufBase actorBufBase = item._0024Qi(_0024CO);
			if (actorBufBase != null)
			{
				item._0024bHC(actorBufBase);
			}
		}
		_0024DO.Clear();
	}
}
