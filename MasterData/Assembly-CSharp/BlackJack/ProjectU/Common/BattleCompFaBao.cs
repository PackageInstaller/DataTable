using System.Collections.Generic;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.Common;

public class BattleCompFaBao(IBattleCompOwner _1) : BattleCompBase(_1), IBattleCompFaBao, IBattleCompBase, IBattleFaBao, IBattleEventProcessor
{
	private ConfigDataFaBaoAttachEnergyInfo _0024RV;

	private int _0024sV;

	private List<int> _0024SV = new List<int>();

	private IBattleCompFormationSetupBase _0024tV;

	private IBattleCompActorContainer _0024TV;

	protected IBattleCompFightBase m_compFight;

	public override bool _0024Fzc()
	{
		if (!base._0024Fzc())
		{
			return false;
		}
		_0024tV = m_owner._0024PyC();
		_0024TV = m_owner._0024pyC();
		m_compFight = m_owner._0024RyC();
		_0024FzA();
		return true;
	}

	public override bool _0024FqC()
	{
		if (!base._0024FqC())
		{
			return false;
		}
		_0024gzA();
		return true;
	}

	private void _0024FzA()
	{
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = _0024tV._0024StC(ControllerId.ControllerId_AttackPlayer0);
		_0024sV = playerTeamBattleFormationInfo.m_fabaoRuleId;
		if (playerTeamBattleFormationInfo.m_fabaoAttachEnergyId > 0)
		{
			_0024RV = ConfigDataLoader.Instance.GetConfigDataFaBaoAttachEnergyInfo(playerTeamBattleFormationInfo.m_fabaoAttachEnergyId);
			if (_0024RV != null && _0024RV.RuleInfo != null)
			{
				_0024sV = _0024RV.RuleId;
			}
		}
		ConfigDataFaBaoRuleInfo configDataFaBaoRuleInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoRuleInfo(_0024sV);
		if (configDataFaBaoRuleInfo != null)
		{
			_0024SV.AddRange(configDataFaBaoRuleInfo.EnergyRecoverRuleIds);
		}
		if (playerTeamBattleFormationInfo.m_fabaoItems.Count <= 0)
		{
			return;
		}
		foreach (PlayerTeamBattleFormationInfo.FaBaoItem fabaoItem in playerTeamBattleFormationInfo.m_fabaoItems)
		{
			ConfigDataFaBaoInfo configDataFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(fabaoItem.m_faBaoInstanceInfo.FaBaoId);
			if (configDataFaBaoInfo != null)
			{
				ConfigDataFaBaoLevelInfo levelInfo = configDataFaBaoInfo.GetLevelInfo(fabaoItem.m_faBaoInstanceInfo.CurLevel.Level);
				if (levelInfo != null)
				{
					_0024SV.AddRange(levelInfo.EnergyRecoverRuleIds);
				}
			}
		}
	}

	private void _0024gzA()
	{
		BattleTeamBase battleTeamBase = _0024pzA();
		if (battleTeamBase == null)
		{
			return;
		}
		ConfigDataFaBaoRuleInfo configDataFaBaoRuleInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoRuleInfo(_0024sV);
		if (configDataFaBaoRuleInfo != null || _0024SV.Count > 0)
		{
			if (configDataFaBaoRuleInfo != null)
			{
				battleTeamBase._0024viA(configDataFaBaoRuleInfo.FaBaoEnergyPoolInit);
				battleTeamBase._0024ViA(configDataFaBaoRuleInfo.FaBaoEnergyPoolMax);
			}
			battleTeamBase._0024wiA(_1: true);
		}
		else
		{
			battleTeamBase._0024viA(ConfigDataLoader.Instance.GetConfigDataFaBaoEnergyPoolInitBase());
			battleTeamBase._0024ViA(ConfigDataLoader.Instance.GetConfigDataFaBaoEnergyPoolMax());
		}
		battleTeamBase.FabaoAttachEnergeConf = _0024RV;
	}

	public void _0024iqC(BattleEvent _1)
	{
		BattleTeamBase battleTeamBase = _0024pzA();
		if (battleTeamBase == null || !battleTeamBase._0024UiA())
		{
			return;
		}
		foreach (int item in _0024SV)
		{
			ConfigDataFaBaoEnergyRecoverRuleInfo configDataFaBaoEnergyRecoverRuleInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoEnergyRecoverRuleInfo(item);
			if (configDataFaBaoEnergyRecoverRuleInfo == null)
			{
				continue;
			}
			int _2 = 1;
			if (_0024GzA(_1, configDataFaBaoEnergyRecoverRuleInfo, ref _2))
			{
				battleTeamBase._0024wPC();
				if (configDataFaBaoEnergyRecoverRuleInfo.Type == FaBaoEnergyRecoverType.FaBaoEnergyRecoverType_BattleTurnStartCustomize)
				{
					battleTeamBase._0024qiA();
				}
				else
				{
					battleTeamBase._0024XPC(configDataFaBaoEnergyRecoverRuleInfo.Point * _2);
				}
			}
		}
	}

	private bool _0024GzA(BattleEvent _1, ConfigDataFaBaoEnergyRecoverRuleInfo _1, ref int _1)
	{
		switch (_1.Type)
		{
		case FaBaoEnergyRecoverType.FaBaoEnergyRecoverType_BattleTurnStart:
		case FaBaoEnergyRecoverType.FaBaoEnergyRecoverType_BattleTurnStartCustomize:
			return _0024HzA(_1, _1);
		case FaBaoEnergyRecoverType.FaBaoEnergyRecoverType_UseSkill:
			return _0024izA(_1, _1);
		case FaBaoEnergyRecoverType.FaBaoEnergyRecoverType_Kill:
			return _0024IzA(_1, _1);
		case FaBaoEnergyRecoverType.FaBaoEnergyRecoverType_Hit:
			return _0024jzA(_1, _1);
		case FaBaoEnergyRecoverType.FaBaoEnergyRecoverType_ChaseAttack:
			return _0024JzA(_1, _1);
		case FaBaoEnergyRecoverType.FaBaoEnergyRecoverType_DoubleAttack:
			return _0024kzA(_1, _1);
		case FaBaoEnergyRecoverType.FaBaoEnergyRecoverType_Fightback:
			return _0024KzA(_1, _1);
		case FaBaoEnergyRecoverType.FaBaoEnergyRecoverType_AttachBuf:
			return _0024LzA(_1, _1);
		case FaBaoEnergyRecoverType.FaBaoEnergyRecoverType_MoveDistance:
			return _0024mzA(_1, _1, ref _1);
		case FaBaoEnergyRecoverType.FaBaoEnergyRecoverType_PassThroughEnemy:
			return _0024NzA(_1, _1, ref _1);
		default:
			return false;
		}
	}

	private bool _0024hzA(BattleActorChar _1, ConfigDataFaBaoEnergyRecoverRuleInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1._0024OeC() || _1._0024oeC())
		{
			return false;
		}
		if (_1._0024kbC() != BattleTeamType.TeamA)
		{
			return false;
		}
		bool result = true;
		if (_1.Career != -1 && _1.Career != (int)_1._0024ibC())
		{
			result = false;
		}
		return result;
	}

	private bool _0024HzA(BattleEvent _1, ConfigDataFaBaoEnergyRecoverRuleInfo _1)
	{
		if (!(_1 is BattleEventOnBattleTurnStart))
		{
			return false;
		}
		return true;
	}

	private bool _0024izA(BattleEvent _1, ConfigDataFaBaoEnergyRecoverRuleInfo _1)
	{
		if (!(_1 is BattleEventOnActorUseSkill battleEventOnActorUseSkill))
		{
			return false;
		}
		if (!_0024hzA(battleEventOnActorUseSkill.Actor, _1))
		{
			return false;
		}
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(battleEventOnActorUseSkill.SkillId);
		RepeatedField<SkillGroup> skillGroupList = ConfigDataLoader.Instance.GetConfigDataSkillGroupSet(configDataSkillInfo.SkillGroupSet).SkillGroupList;
		if (_1.P1 >= 0 && !skillGroupList.ContainsForSkillGroup((SkillGroup)_1.P1))
		{
			return false;
		}
		return true;
	}

	private bool _0024IzA(BattleEvent _1, ConfigDataFaBaoEnergyRecoverRuleInfo _1)
	{
		if (!(_1 is BattleEventOnActorDie battleEventOnActorDie))
		{
			return false;
		}
		if (!_0024hzA(battleEventOnActorDie.AttackActor, _1))
		{
			return false;
		}
		if (_1.P2.Count > 0)
		{
			foreach (int item in _1.P2)
			{
				if (battleEventOnActorDie.AttackActor._0024QBC(item) == null)
				{
					return false;
				}
			}
		}
		return true;
	}

	private bool _0024jzA(BattleEvent _1, ConfigDataFaBaoEnergyRecoverRuleInfo _1)
	{
		if (!(_1 is BattleEventOnActorOnHit battleEventOnActorOnHit))
		{
			return false;
		}
		if (battleEventOnActorOnHit.DamageInfo == null)
		{
			return false;
		}
		if (!_0024hzA((BattleActorChar)battleEventOnActorOnHit.DamageInfo.m_srcActor, _1))
		{
			return false;
		}
		return true;
	}

	private bool _0024JzA(BattleEvent _1, ConfigDataFaBaoEnergyRecoverRuleInfo _1)
	{
		return _0024lzA(_1, _1, DamageFlag.DamageFlag_ChaseAttack);
	}

	private bool _0024kzA(BattleEvent _1, ConfigDataFaBaoEnergyRecoverRuleInfo _1)
	{
		return _0024lzA(_1, _1, DamageFlag.DamageFlag_DoubleAttack);
	}

	private bool _0024KzA(BattleEvent _1, ConfigDataFaBaoEnergyRecoverRuleInfo _1)
	{
		return _0024lzA(_1, _1, DamageFlag.DamageFlag_Fightback);
	}

	private bool _0024lzA(BattleEvent _1, ConfigDataFaBaoEnergyRecoverRuleInfo _1, DamageFlag _1)
	{
		if (!(_1 is BattleEventOnActorOnHit battleEventOnActorOnHit))
		{
			return false;
		}
		if (battleEventOnActorOnHit.DamageInfo == null)
		{
			return false;
		}
		if (!_0024hzA((BattleActorChar)battleEventOnActorOnHit.DamageInfo.m_srcActor, _1))
		{
			return false;
		}
		if (((uint)battleEventOnActorOnHit.DamageInfo.m_damageFlag & (uint)_1) == 0)
		{
			return false;
		}
		return true;
	}

	private bool _0024LzA(BattleEvent _1, ConfigDataFaBaoEnergyRecoverRuleInfo _1)
	{
		if (!(_1 is BattleEventBufAttach battleEventBufAttach))
		{
			return false;
		}
		BattleActorChar battleActorChar = _0024TV._0024mqC(battleEventBufAttach.ActorId);
		if (battleActorChar == null)
		{
			return false;
		}
		if (!_0024hzA(battleActorChar, _1))
		{
			return false;
		}
		return battleEventBufAttach.BufId == _1.P1;
	}

	private bool _0024mzA(BattleEvent _1, ConfigDataFaBaoEnergyRecoverRuleInfo _1, ref int _1)
	{
		if (_0024MzA(_1, _1, ref _1))
		{
			return true;
		}
		if (_0024nzA(_1, _1, ref _1))
		{
			return true;
		}
		return false;
	}

	private bool _0024MzA(BattleEvent _1, ConfigDataFaBaoEnergyRecoverRuleInfo _1, ref int _1)
	{
		if (!(_1 is BattleEventOnActorActionExec { Actor: var actor }))
		{
			return false;
		}
		if (actor == null)
		{
			return false;
		}
		if (!_0024hzA(actor, _1))
		{
			return false;
		}
		_1 = actor._0024GEC();
		return true;
	}

	private bool _0024nzA(BattleEvent _1, ConfigDataFaBaoEnergyRecoverRuleInfo _1, ref int _1)
	{
		if (!(_1 is BattleEventTeleportToFar { Actor: var actor } battleEventTeleportToFar))
		{
			return false;
		}
		if (actor == null)
		{
			return false;
		}
		if (!_0024hzA(actor, _1))
		{
			return false;
		}
		int count = battleEventTeleportToFar.TeleportToFarInfo.m_path.Count;
		if (count == 0)
		{
			_1 = 0;
		}
		else
		{
			_1 = count - 1;
		}
		return true;
	}

	private bool _0024NzA(BattleEvent _1, ConfigDataFaBaoEnergyRecoverRuleInfo _1, ref int _1)
	{
		if (_0024ozA(_1, _1, ref _1))
		{
			return true;
		}
		if (_0024OzA(_1, _1, ref _1))
		{
			return true;
		}
		return false;
	}

	private bool _0024ozA(BattleEvent _1, ConfigDataFaBaoEnergyRecoverRuleInfo _1, ref int _1)
	{
		if (!(_1 is BattleEventOnActorActionExec { Actor: var actor }))
		{
			return false;
		}
		if (actor == null)
		{
			return false;
		}
		if (!_0024hzA(actor, _1))
		{
			return false;
		}
		MovePassThroughInfo movePassThroughInfo = m_compFight._0024OUC();
		if (movePassThroughInfo == null || movePassThroughInfo.m_actorId != actor._0024EbC())
		{
			return false;
		}
		_1 = movePassThroughInfo.m_passThroughEnemyCount;
		return true;
	}

	private bool _0024OzA(BattleEvent _1, ConfigDataFaBaoEnergyRecoverRuleInfo _1, ref int _1)
	{
		if (!(_1 is BattleEventTeleportToFar { Actor: var actor } battleEventTeleportToFar))
		{
			return false;
		}
		if (actor == null)
		{
			return false;
		}
		if (!_0024hzA(actor, _1))
		{
			return false;
		}
		_1 = battleEventTeleportToFar.TeleportToFarInfo.m_passThroughEnemyCount;
		return true;
	}

	private BattleTeamBase _0024pzA()
	{
		return _0024TV._0024IqC(ControllerId.ControllerId_AttackPlayer0);
	}
}
