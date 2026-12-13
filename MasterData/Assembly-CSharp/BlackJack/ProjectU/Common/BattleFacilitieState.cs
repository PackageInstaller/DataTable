using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleFacilitieState
{
	private bool _0024uo;

	private int _0024Uo = -1;

	private BattleActorFacilitie _0024vo;

	private ConfigDataFacilitieStateInfo _0024Vo;

	private Dictionary<BattleActorChar, int> _0024wo = new Dictionary<BattleActorChar, int>();

	private int _0024Wo;

	private Dictionary<BattleActorChar, bool> _0024xo = new Dictionary<BattleActorChar, bool>();

	public ConfigDataFacilitieStateInfo Config => _0024Vo;

	public bool IsTriggerMaxTime
	{
		get
		{
			if (_0024Vo.TriggerCount > 0)
			{
				return _0024Uo <= 0;
			}
			return false;
		}
	}

	public int AuraBufId => _0024Vo.FluenceBufId;

	public int RangeScopeExtend => _0024Vo.FluenceScope;

	public int RangeScopeExtendByBufRangeToForm => _0024Vo.FluenceScopeByBufRangeToForm;

	public BattleFacilitieState(ConfigDataFacilitieStateInfo _1, BattleActorFacilitie _1)
	{
		_0024Vo = _1;
		_0024vo = _1;
		if (_0024Vo.TriggerCount > 0)
		{
			_0024Uo = Math.Max(1, _0024Vo.TriggerCount);
		}
	}

	public void _0024McA()
	{
		for (int i = 0; i < Config.BuffList.Count; i++)
		{
			_0024vo._0024EGC(Config.BuffList.get_Item(i), 1, -1, BufSrcType.None, null, null, null, null);
		}
		foreach (BattleGrid occupyGrid in _0024vo.OccupyGrids)
		{
			_0024ScA(occupyGrid);
		}
		if (_0024Vo.TriggerCount > 0)
		{
			_0024Uo = Math.Max(1, _0024Vo.TriggerCount);
		}
		_0024uo = false;
	}

	public void _0024ncA()
	{
		_0024TcA();
	}

	public bool _0024NcA(BattleActorChar _1)
	{
		if (!((BattleBase)((IBattleActorCompOwner)_1)._0024qsC())._0024CWA())
		{
			return false;
		}
		if (_0024uo)
		{
			return false;
		}
		if (_1._0024MFC() || _1._0024ojC())
		{
			return false;
		}
		if (Config.ValidCamp.Count > 0 && !Config.ValidCamp.Contains((int)_1._0024gFC()))
		{
			return false;
		}
		if (Config.ValidSign.Count > 0 && !Config.ValidSign.Contains((int)_1._0024cFC()))
		{
			return false;
		}
		if (Config.ValidTarget > 0 && !ActorBufTargetFilter._0024vT(_0024vo, _1, Config.ValidTarget, null))
		{
			return false;
		}
		return true;
	}

	public bool _0024ocA(BattleActorChar _1)
	{
		if (!((BattleBase)((IBattleActorCompOwner)_1)._0024qsC())._0024CWA())
		{
			return false;
		}
		if (_0024uo)
		{
			return false;
		}
		if (Config.ValidCamp.Count > 0 && !Config.ValidCamp.Contains((int)_1._0024gFC()))
		{
			return false;
		}
		if (Config.ValidSign.Count > 0 && !Config.ValidSign.Contains((int)_1._0024cFC()))
		{
			return false;
		}
		if (Config.ValidFluenceTarget > 0 && !ActorBufTargetFilter._0024vT(_0024vo, _1, Config.ValidFluenceTarget, null))
		{
			return false;
		}
		return true;
	}

	public void _0024OcA(BattleActorChar _1, bool _1)
	{
		if (!_0024NcA(_1))
		{
			return;
		}
		if (_1)
		{
			if (_0024Vo.TriggerFuncTp == TriggerFuncType.TriggerFuncType_StayImm || _0024Vo.TriggerFuncTp == TriggerFuncType.TriggerFuncType_Enter)
			{
				_0024rcA(_1);
				if (IsTriggerMaxTime)
				{
					_0024QcA();
				}
			}
		}
		else if (_0024Vo.TriggerFuncTp == TriggerFuncType.TriggerFuncType_Enter)
		{
			_0024rcA(_1);
			if (IsTriggerMaxTime)
			{
				_0024QcA();
			}
		}
	}

	public void _0024pcA(BattleActorChar _1, bool _1)
	{
		if (!_0024ocA(_1))
		{
			return;
		}
		if (_1)
		{
			if (_0024Vo.TriggerFuncTp == TriggerFuncType.TriggerFuncType_StayImm || _0024Vo.TriggerFuncTp == TriggerFuncType.TriggerFuncType_Enter)
			{
				_0024rcA(_1);
				if (IsTriggerMaxTime)
				{
					_0024QcA();
				}
			}
		}
		else if (_0024Vo.TriggerFuncTp == TriggerFuncType.TriggerFuncType_Enter)
		{
			_0024rcA(_1);
			if (IsTriggerMaxTime)
			{
				_0024QcA();
			}
		}
	}

	public void _0024PcA()
	{
		if (_0024Vo.TriggerFuncTp == TriggerFuncType.TriggerFuncType_UnoccupyImm)
		{
			_0024QcA();
		}
	}

	public void _0024qcA()
	{
		_0024xo.Clear();
		if (_0024Vo.TriggerFuncTp == TriggerFuncType.TriggerFuncType_Stay)
		{
			foreach (BattleActorChar item in _0024vo._0024uBA())
			{
				if (_0024NcA(item) && _0024rcA(item))
				{
					_0024xo.Add(item, value: true);
				}
			}
			foreach (BattleActorChar item2 in _0024vo._0024UBA())
			{
				if (_0024ocA(item2) && !_0024xo.ContainsKey(item2) && _0024rcA(item2))
				{
					_0024xo.Add(item2, value: true);
				}
			}
		}
		if (_0024xo.Count > 0 && IsTriggerMaxTime)
		{
			_0024QcA();
		}
	}

	private void _0024QcA()
	{
		if (_0024Vo.TriggerToState > 0)
		{
			_0024vo._0024rBA(_0024Vo.TriggerToState);
		}
		else if (_0024Vo.TriggerToState < 0)
		{
			_0024vo._0024OjC();
			_0024vo._0024SZA(_0024vo, DeadType.DeadType_Normal, _1: false, 0, 0);
			_0024vo._0024SZA(_0024vo, DeadType.DeadType_Normal, _1: true, 0, 0);
			BattleEventFacilitieTrigger battleEventFacilitieTrigger = new BattleEventFacilitieTrigger(_0024vo._0024MIC(), _0024vo._0024AFC(), _0024Vo.TriggerToState);
			((IBattleActorCompOwner)_0024vo)._0024qsC()._0024rfd(battleEventFacilitieTrigger);
		}
	}

	public bool _0024rcA(BattleActorChar _1)
	{
		if (IsTriggerMaxTime)
		{
			return false;
		}
		_0024uo = true;
		if (_0024Vo.TriggerCamp && _0024vo._0024gFC() != _1._0024gFC())
		{
			BattleTeamBase battleTeamBase = ((IBattleCompOwner)(BattleBase)((IBattleActorCompOwner)_0024vo)._0024qsC())._0024rCd()._0024gvC(0, _1._0024gFC(), _1: true);
			if (battleTeamBase != null)
			{
				_0024vo._0024ii(battleTeamBase);
			}
		}
		_0024vo._0024XBA(_1._0024lFC());
		if (_0024Vo.TriggerCount > 0)
		{
			_0024Uo--;
		}
		_0024uo = false;
		return true;
	}

	public bool _0024RcA(BattleActorChar _1, bool _1 = false)
	{
		bool result = false;
		if (_1 != null)
		{
			if (!_0024NcA(_1))
			{
				return false;
			}
			if (!_1)
			{
				result = _0024rcA(_1);
			}
		}
		if (_1)
		{
			_0024QcA();
		}
		else if (IsTriggerMaxTime)
		{
			_0024QcA();
		}
		return result;
	}

	public void _0024scA(bool _1)
	{
		if (_1)
		{
			ActorSkillNormalAttackBase actorSkillNormalAttackBase = _0024vo._0024QIC();
			if (actorSkillNormalAttackBase == null)
			{
				return;
			}
			BattleGrid battleGrid = _0024vo._0024SFC();
			if (actorSkillNormalAttackBase._0024mtC(battleGrid, battleGrid).Count == 0)
			{
				return;
			}
		}
		_0024rcA(_0024vo);
		if (IsTriggerMaxTime)
		{
			_0024QcA();
		}
	}

	public void _0024ScA(BattleGrid _1)
	{
		if (_0024Vo.GridModify >= 0 && Enum.IsDefined(typeof(GridType), _0024Vo.GridModify))
		{
			_1._0024eH((GridType)_0024Vo.GridModify, _1: false, _0024vo._0024gFC(), _0024vo);
		}
		else
		{
			_1._0024EH();
		}
	}

	public void _0024tcA(List<BattleGrid> _1)
	{
		_0024Wo++;
		for (int i = 0; i < _1.Count; i++)
		{
			BattleActorChar battleActorChar = _1.get_Item(i)._0024JH();
			if (battleActorChar != null && _0024ocA(battleActorChar))
			{
				int value = 0;
				if (_0024wo.TryGetValue(battleActorChar, out value))
				{
					_0024wo.set_Item(battleActorChar, _0024Wo);
				}
				else
				{
					_0024wo.Add(battleActorChar, _0024Wo);
				}
			}
		}
		List<KeyValuePair<BattleActorChar, int>> list = _0024wo.ToList();
		list.Sort((KeyValuePair<BattleActorChar, int> keyValuePair, KeyValuePair<BattleActorChar, int> keyValuePair2) => keyValuePair.Key._0024AFC() - keyValuePair.Key._0024AFC());
		for (int num = 0; num < list.Count; num++)
		{
			if (list.get_Item(num).Value < _0024Wo)
			{
				ActorBufBase actorBufBase = list.get_Item(num).Key._0024Qi(_0024vo);
				if (actorBufBase != null)
				{
					list.get_Item(num).Key._0024fGC(actorBufBase);
				}
				_0024wo.Remove(list.get_Item(num).Key);
			}
			else
			{
				BattleActorChar key = list.get_Item(num).Key;
				if (key._0024Qi(_0024vo) == null)
				{
					key._0024EGC(AuraBufId, 1, -1, BufSrcType.FacilityApply, _0024vo, null, null, null);
				}
			}
		}
	}

	private void _0024TcA()
	{
		List<BattleActorChar> list = _0024wo.Keys.ToList();
		list.Sort((BattleActorChar battleActorChar, BattleActorChar battleActorChar2) => battleActorChar._0024AFC() - battleActorChar2._0024AFC());
		foreach (BattleActorChar item in list)
		{
			ActorBufBase actorBufBase = item._0024Qi(_0024vo);
			if (actorBufBase != null)
			{
				item._0024fGC(actorBufBase);
			}
		}
		_0024wo.Clear();
	}
}
