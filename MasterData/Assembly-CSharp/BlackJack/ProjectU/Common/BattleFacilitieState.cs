using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleFacilitieState
{
	private bool _0024AO;

	private int _0024bO = -1;

	private BattleActorFacilitie _0024BO;

	private ConfigDataFacilitieStateInfo _0024cO;

	private Dictionary<BattleActorChar, int> _0024CO = new Dictionary<BattleActorChar, int>();

	private int _0024dO;

	private Dictionary<BattleActorChar, bool> _0024DO = new Dictionary<BattleActorChar, bool>();

	public ConfigDataFacilitieStateInfo Config => _0024cO;

	public bool IsTriggerMaxTime
	{
		get
		{
			if (_0024cO.TriggerCount > 0)
			{
				return _0024bO <= 0;
			}
			return false;
		}
	}

	public int AuraBufId => _0024cO.FluenceBufId;

	public int RangeScopeExtend => _0024cO.FluenceScope;

	public int RangeScopeExtendByBufRangeToForm => _0024cO.FluenceScopeByBufRangeToForm;

	public BattleFacilitieState(ConfigDataFacilitieStateInfo _1, BattleActorFacilitie _1)
	{
		_0024cO = _1;
		_0024BO = _1;
		if (_0024cO.TriggerCount > 0)
		{
			_0024bO = Math.Max(1, _0024cO.TriggerCount);
		}
	}

	public void _0024pcA()
	{
		for (int i = 0; i < Config.BuffList.Count; i++)
		{
			_0024BO._0024jcC(Config.BuffList.get_Item(i), 1, -1, BufSrcType.None, null, null, null, null);
		}
		foreach (BattleGrid occupyGrid in _0024BO.OccupyGrids)
		{
			_0024vcA(occupyGrid);
		}
		if (_0024cO.TriggerCount > 0)
		{
			_0024bO = Math.Max(1, _0024cO.TriggerCount);
		}
		_0024AO = false;
	}

	public void _0024PcA()
	{
		_0024wcA();
	}

	public bool _0024qcA(BattleActorChar _1)
	{
		if (!((BattleBase)((IBattleActorCompOwner)_1)._0024tNC())._0024bWA())
		{
			return false;
		}
		if (_0024AO)
		{
			return false;
		}
		if (_1._0024QbC() || _1._0024sEC())
		{
			return false;
		}
		if (Config.ValidCamp.Count > 0 && !Config.ValidCamp.Contains((int)_1._0024kbC()))
		{
			return false;
		}
		if (Config.ValidSign.Count > 0 && !Config.ValidSign.Contains((int)_1._0024gbC()))
		{
			return false;
		}
		if (Config.ValidTarget > 0 && !ActorBufTargetFilter._0024VT(_0024BO, _1, Config.ValidTarget, null))
		{
			return false;
		}
		return true;
	}

	public bool _0024QcA(BattleActorChar _1)
	{
		if (!((BattleBase)((IBattleActorCompOwner)_1)._0024tNC())._0024bWA())
		{
			return false;
		}
		if (_0024AO)
		{
			return false;
		}
		if (Config.ValidCamp.Count > 0 && !Config.ValidCamp.Contains((int)_1._0024kbC()))
		{
			return false;
		}
		if (Config.ValidSign.Count > 0 && !Config.ValidSign.Contains((int)_1._0024gbC()))
		{
			return false;
		}
		if (Config.ValidFluenceTarget > 0 && !ActorBufTargetFilter._0024VT(_0024BO, _1, Config.ValidFluenceTarget, null))
		{
			return false;
		}
		return true;
	}

	public void _0024rcA(BattleActorChar _1, bool _1)
	{
		if (!_0024qcA(_1))
		{
			return;
		}
		if (_1)
		{
			if (_0024cO.TriggerFuncTp == TriggerFuncType.TriggerFuncType_StayImm || _0024cO.TriggerFuncTp == TriggerFuncType.TriggerFuncType_Enter)
			{
				_0024TcA(_1);
				if (IsTriggerMaxTime)
				{
					_0024tcA();
				}
			}
		}
		else if (_0024cO.TriggerFuncTp == TriggerFuncType.TriggerFuncType_Enter)
		{
			_0024TcA(_1);
			if (IsTriggerMaxTime)
			{
				_0024tcA();
			}
		}
	}

	public void _0024RcA(BattleActorChar _1, bool _1)
	{
		if (!_0024QcA(_1))
		{
			return;
		}
		if (_1)
		{
			if (_0024cO.TriggerFuncTp == TriggerFuncType.TriggerFuncType_StayImm || _0024cO.TriggerFuncTp == TriggerFuncType.TriggerFuncType_Enter)
			{
				_0024TcA(_1);
				if (IsTriggerMaxTime)
				{
					_0024tcA();
				}
			}
		}
		else if (_0024cO.TriggerFuncTp == TriggerFuncType.TriggerFuncType_Enter)
		{
			_0024TcA(_1);
			if (IsTriggerMaxTime)
			{
				_0024tcA();
			}
		}
	}

	public void _0024scA()
	{
		if (_0024cO.TriggerFuncTp == TriggerFuncType.TriggerFuncType_UnoccupyImm)
		{
			_0024tcA();
		}
	}

	public void _0024ScA()
	{
		_0024DO.Clear();
		if (_0024cO.TriggerFuncTp == TriggerFuncType.TriggerFuncType_Stay)
		{
			foreach (BattleActorChar item in _0024BO._0024WBA())
			{
				if (_0024qcA(item) && _0024TcA(item))
				{
					_0024DO.Add(item, value: true);
				}
			}
			foreach (BattleActorChar item2 in _0024BO._0024xBA())
			{
				if (_0024QcA(item2) && !_0024DO.ContainsKey(item2) && _0024TcA(item2))
				{
					_0024DO.Add(item2, value: true);
				}
			}
		}
		if (_0024DO.Count > 0 && IsTriggerMaxTime)
		{
			_0024tcA();
		}
	}

	private void _0024tcA()
	{
		if (_0024cO.TriggerToState > 0)
		{
			_0024BO._0024TBA(_0024cO.TriggerToState);
		}
		else if (_0024cO.TriggerToState < 0)
		{
			_0024BO._0024SEC();
			_0024BO._0024rZA(_0024BO, DeadType.DeadType_Normal, _1: false, 0, 0);
			_0024BO._0024rZA(_0024BO, DeadType.DeadType_Normal, _1: true, 0, 0);
			BattleEventFacilitieTrigger battleEventFacilitieTrigger = new BattleEventFacilitieTrigger(_0024BO._0024QeC(), _0024BO._0024EbC(), _0024cO.TriggerToState);
			((IBattleActorCompOwner)_0024BO)._0024tNC()._0024pAd(battleEventFacilitieTrigger);
		}
	}

	public bool _0024TcA(BattleActorChar _1)
	{
		if (IsTriggerMaxTime)
		{
			return false;
		}
		_0024AO = true;
		if (_0024cO.TriggerCamp && _0024BO._0024kbC() != _1._0024kbC())
		{
			BattleTeamBase battleTeamBase = ((IBattleCompOwner)(BattleBase)((IBattleActorCompOwner)_0024BO)._0024tNC())._0024pyC()._0024DQC(0, _1._0024kbC(), _1: true);
			if (battleTeamBase != null)
			{
				_0024BO._0024ii(battleTeamBase);
			}
		}
		_0024BO._0024acA(_1._0024pbC());
		if (_0024cO.TriggerCount > 0)
		{
			_0024bO--;
		}
		_0024AO = false;
		return true;
	}

	public bool _0024ucA(BattleActorChar _1, bool _1 = false)
	{
		bool result = false;
		if (_1 != null)
		{
			if (!_0024qcA(_1))
			{
				return false;
			}
			if (!_1)
			{
				result = _0024TcA(_1);
			}
		}
		if (_1)
		{
			_0024tcA();
		}
		else if (IsTriggerMaxTime)
		{
			_0024tcA();
		}
		return result;
	}

	public void _0024UcA(bool _1)
	{
		if (_1)
		{
			ActorSkillNormalAttackBase actorSkillNormalAttackBase = _0024BO._0024UeC();
			if (actorSkillNormalAttackBase == null)
			{
				return;
			}
			BattleGrid battleGrid = _0024BO._0024WbC();
			if (actorSkillNormalAttackBase._0024POC(battleGrid, battleGrid).Count == 0)
			{
				return;
			}
		}
		_0024TcA(_0024BO);
		if (IsTriggerMaxTime)
		{
			_0024tcA();
		}
	}

	public void _0024vcA(BattleGrid _1)
	{
		if (_0024cO.GridModify >= 0 && Enum.IsDefined(typeof(GridType), _0024cO.GridModify))
		{
			_1._0024DH((GridType)_0024cO.GridModify, _1: false, _0024BO._0024kbC(), _0024BO);
		}
		else
		{
			_1._0024eH();
		}
	}

	public void _0024VcA(List<BattleGrid> _1)
	{
		_0024dO++;
		for (int i = 0; i < _1.Count; i++)
		{
			BattleActorChar battleActorChar = _1.get_Item(i)._0024jH();
			if (battleActorChar != null && _0024QcA(battleActorChar))
			{
				int value = 0;
				if (_0024CO.TryGetValue(battleActorChar, out value))
				{
					_0024CO.set_Item(battleActorChar, _0024dO);
				}
				else
				{
					_0024CO.Add(battleActorChar, _0024dO);
				}
			}
		}
		List<KeyValuePair<BattleActorChar, int>> list = _0024CO.ToList();
		list.Sort((KeyValuePair<BattleActorChar, int> keyValuePair, KeyValuePair<BattleActorChar, int> keyValuePair2) => keyValuePair.Key._0024EbC() - keyValuePair.Key._0024EbC());
		for (int num = 0; num < list.Count; num++)
		{
			if (list.get_Item(num).Value < _0024dO)
			{
				ActorBufBase actorBufBase = list.get_Item(num).Key._0024Qi(_0024BO);
				if (actorBufBase != null)
				{
					list.get_Item(num).Key._0024JcC(actorBufBase);
				}
				_0024CO.Remove(list.get_Item(num).Key);
			}
			else
			{
				BattleActorChar key = list.get_Item(num).Key;
				if (key._0024Qi(_0024BO) == null)
				{
					key._0024jcC(AuraBufId, 1, -1, BufSrcType.FacilityApply, _0024BO, null, null, null);
				}
			}
		}
	}

	private void _0024wcA()
	{
		List<BattleActorChar> list = _0024CO.Keys.ToList();
		list.Sort((BattleActorChar battleActorChar, BattleActorChar battleActorChar2) => battleActorChar._0024EbC() - battleActorChar2._0024EbC());
		foreach (BattleActorChar item in list)
		{
			ActorBufBase actorBufBase = item._0024Qi(_0024BO);
			if (actorBufBase != null)
			{
				item._0024JcC(actorBufBase);
			}
		}
		_0024CO.Clear();
	}
}
