using System.Collections.Generic;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.Common;

public class BattleCompFaBao(IBattleCompOwner p1) : BattleCompBase(p1), IBattleCompFaBao, IBattleCompBase, IBattleFaBao, IBattleEventProcessor
{
	private ConfigDataFaBaoAttachEnergyInfo _0024lw;

	private int _0024Lw;

	private List<int> _0024mw = new List<int>();

	private IBattleCompFormationSetupBase _0024Mw;

	private IBattleCompActorContainer _0024nw;

	protected IBattleCompFightBase m_compFight;

	public override bool _0024WeC()
	{
		if (!base._0024WeC())
		{
			return false;
		}
		_0024Mw = m_owner._0024TDd();
		_0024nw = m_owner._0024tDd();
		m_compFight = m_owner._0024VDd();
		_0024LZA();
		return true;
	}

	public override bool _0024IVC()
	{
		if (!base._0024IVC())
		{
			return false;
		}
		_0024mZA();
		return true;
	}

	private void _0024LZA()
	{
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = _0024Mw._0024VYC(ControllerId.ControllerId_AttackPlayer0);
		_0024Lw = playerTeamBattleFormationInfo.m_fabaoRuleId;
		if (playerTeamBattleFormationInfo.m_fabaoAttachEnergyId > 0)
		{
			_0024lw = ConfigDataLoader.Instance.GetConfigDataFaBaoAttachEnergyInfo(playerTeamBattleFormationInfo.m_fabaoAttachEnergyId);
			if (_0024lw != null && _0024lw.RuleInfo != null)
			{
				_0024Lw = _0024lw.RuleId;
			}
		}
		ConfigDataFaBaoRuleInfo configDataFaBaoRuleInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoRuleInfo(_0024Lw);
		if (configDataFaBaoRuleInfo != null)
		{
			_0024mw.AddRange(configDataFaBaoRuleInfo.EnergyRecoverRuleIds);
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
					_0024mw.AddRange(levelInfo.EnergyRecoverRuleIds);
				}
			}
		}
	}

	private void _0024mZA()
	{
		BattleTeamBase battleTeamBase = _0024vZA();
		if (battleTeamBase == null)
		{
			return;
		}
		ConfigDataFaBaoRuleInfo configDataFaBaoRuleInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoRuleInfo(_0024Lw);
		if (configDataFaBaoRuleInfo != null || _0024mw.Count > 0)
		{
			if (configDataFaBaoRuleInfo != null)
			{
				battleTeamBase._0024GIA(configDataFaBaoRuleInfo.FaBaoEnergyPoolInit);
				battleTeamBase._0024hIA(configDataFaBaoRuleInfo.FaBaoEnergyPoolMax);
			}
			battleTeamBase._0024HIA(p1: true);
		}
		else
		{
			battleTeamBase._0024GIA(ConfigDataLoader.Instance.GetConfigDataFaBaoEnergyPoolInitBase());
			battleTeamBase._0024hIA(ConfigDataLoader.Instance.GetConfigDataFaBaoEnergyPoolMax());
		}
		battleTeamBase.FabaoAttachEnergeConf = _0024lw;
	}

	public void _0024lVC(BattleEvent p1)
	{
		BattleTeamBase battleTeamBase = _0024vZA();
		if (battleTeamBase == null || !battleTeamBase._0024gIA())
		{
			return;
		}
		foreach (int item in _0024mw)
		{
			ConfigDataFaBaoEnergyRecoverRuleInfo configDataFaBaoEnergyRecoverRuleInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoEnergyRecoverRuleInfo(item);
			if (configDataFaBaoEnergyRecoverRuleInfo == null)
			{
				continue;
			}
			int p2 = 1;
			if (_0024MZA(p1, configDataFaBaoEnergyRecoverRuleInfo, ref p2))
			{
				battleTeamBase._0024uvC();
				if (configDataFaBaoEnergyRecoverRuleInfo.Type == FaBaoEnergyRecoverType.FaBaoEnergyRecoverType_BattleTurnStartCustomize)
				{
					battleTeamBase._0024BIA();
				}
				else
				{
					battleTeamBase._0024VvC(configDataFaBaoEnergyRecoverRuleInfo.Point * p2);
				}
			}
		}
	}

	private bool _0024MZA(BattleEvent p1, ConfigDataFaBaoEnergyRecoverRuleInfo p2, ref int p3)
	{
		switch (p2.Type)
		{
		case FaBaoEnergyRecoverType.FaBaoEnergyRecoverType_BattleTurnStart:
		case FaBaoEnergyRecoverType.FaBaoEnergyRecoverType_BattleTurnStartCustomize:
			return _0024NZA(p1, p2);
		case FaBaoEnergyRecoverType.FaBaoEnergyRecoverType_UseSkill:
			return _0024oZA(p1, p2);
		case FaBaoEnergyRecoverType.FaBaoEnergyRecoverType_Kill:
			return _0024OZA(p1, p2);
		case FaBaoEnergyRecoverType.FaBaoEnergyRecoverType_Hit:
			return _0024pZA(p1, p2);
		case FaBaoEnergyRecoverType.FaBaoEnergyRecoverType_ChaseAttack:
			return _0024PZA(p1, p2);
		case FaBaoEnergyRecoverType.FaBaoEnergyRecoverType_DoubleAttack:
			return _0024qZA(p1, p2);
		case FaBaoEnergyRecoverType.FaBaoEnergyRecoverType_Fightback:
			return _0024QZA(p1, p2);
		case FaBaoEnergyRecoverType.FaBaoEnergyRecoverType_AttachBuf:
			return _0024RZA(p1, p2);
		case FaBaoEnergyRecoverType.FaBaoEnergyRecoverType_MoveDistance:
			return _0024sZA(p1, p2, ref p3);
		case FaBaoEnergyRecoverType.FaBaoEnergyRecoverType_PassThroughEnemy:
			return _0024TZA(p1, p2, ref p3);
		default:
			return false;
		}
	}

	private bool _0024nZA(BattleActorChar p1, ConfigDataFaBaoEnergyRecoverRuleInfo p2)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1._0024gJC() || p1._0024FJC())
		{
			return false;
		}
		if (p1._0024BGC() != BattleTeamType.TeamA)
		{
			return false;
		}
		bool result = true;
		if (p2.Career != -1 && p2.Career != (int)p1._0024ZgC())
		{
			result = false;
		}
		return result;
	}

	private bool _0024NZA(BattleEvent p1, ConfigDataFaBaoEnergyRecoverRuleInfo p2)
	{
		if (!(p1 is BattleEventOnBattleTurnStart))
		{
			return false;
		}
		return true;
	}

	private bool _0024oZA(BattleEvent p1, ConfigDataFaBaoEnergyRecoverRuleInfo p2)
	{
		if (!(p1 is BattleEventOnActorUseSkill battleEventOnActorUseSkill))
		{
			return false;
		}
		if (!_0024nZA(battleEventOnActorUseSkill.Actor, p2))
		{
			return false;
		}
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(battleEventOnActorUseSkill.SkillId);
		RepeatedField<SkillGroup> skillGroupList = ConfigDataLoader.Instance.GetConfigDataSkillGroupSet(configDataSkillInfo.SkillGroupSet).SkillGroupList;
		if (p2.P1 >= 0 && !skillGroupList.ContainsForSkillGroup((SkillGroup)p2.P1))
		{
			return false;
		}
		return true;
	}

	private bool _0024OZA(BattleEvent p1, ConfigDataFaBaoEnergyRecoverRuleInfo p2)
	{
		if (!(p1 is BattleEventOnActorDie battleEventOnActorDie))
		{
			return false;
		}
		if (!_0024nZA(battleEventOnActorDie.AttackActor, p2))
		{
			return false;
		}
		if (p2.P2.Count > 0)
		{
			foreach (int item in p2.P2)
			{
				if (battleEventOnActorDie.AttackActor._0024ihC(item) == null)
				{
					return false;
				}
			}
		}
		return true;
	}

	private bool _0024pZA(BattleEvent p1, ConfigDataFaBaoEnergyRecoverRuleInfo p2)
	{
		if (!(p1 is BattleEventOnActorOnHit battleEventOnActorOnHit))
		{
			return false;
		}
		if (battleEventOnActorOnHit.DamageInfo == null)
		{
			return false;
		}
		if (!_0024nZA((BattleActorChar)battleEventOnActorOnHit.DamageInfo.m_srcActor, p2))
		{
			return false;
		}
		return true;
	}

	private bool _0024PZA(BattleEvent p1, ConfigDataFaBaoEnergyRecoverRuleInfo p2)
	{
		return _0024rZA(p1, p2, DamageFlag.DamageFlag_ChaseAttack);
	}

	private bool _0024qZA(BattleEvent p1, ConfigDataFaBaoEnergyRecoverRuleInfo p2)
	{
		return _0024rZA(p1, p2, DamageFlag.DamageFlag_DoubleAttack);
	}

	private bool _0024QZA(BattleEvent p1, ConfigDataFaBaoEnergyRecoverRuleInfo p2)
	{
		return _0024rZA(p1, p2, DamageFlag.DamageFlag_Fightback);
	}

	private bool _0024rZA(BattleEvent p1, ConfigDataFaBaoEnergyRecoverRuleInfo p2, DamageFlag p3)
	{
		if (!(p1 is BattleEventOnActorOnHit battleEventOnActorOnHit))
		{
			return false;
		}
		if (battleEventOnActorOnHit.DamageInfo == null)
		{
			return false;
		}
		if (!_0024nZA((BattleActorChar)battleEventOnActorOnHit.DamageInfo.m_srcActor, p2))
		{
			return false;
		}
		if (((uint)battleEventOnActorOnHit.DamageInfo.m_damageFlag & (uint)p3) == 0)
		{
			return false;
		}
		return true;
	}

	private bool _0024RZA(BattleEvent p1, ConfigDataFaBaoEnergyRecoverRuleInfo p2)
	{
		if (!(p1 is BattleEventBufAttach battleEventBufAttach))
		{
			return false;
		}
		BattleActorChar battleActorChar = _0024nw._0024pVC(battleEventBufAttach.ActorId);
		if (battleActorChar == null)
		{
			return false;
		}
		if (!_0024nZA(battleActorChar, p2))
		{
			return false;
		}
		return battleEventBufAttach.BufId == p2.P1;
	}

	private bool _0024sZA(BattleEvent p1, ConfigDataFaBaoEnergyRecoverRuleInfo p2, ref int p3)
	{
		if (_0024SZA(p1, p2, ref p3))
		{
			return true;
		}
		if (_0024tZA(p1, p2, ref p3))
		{
			return true;
		}
		return false;
	}

	private bool _0024SZA(BattleEvent p1, ConfigDataFaBaoEnergyRecoverRuleInfo p2, ref int p3)
	{
		if (!(p1 is BattleEventOnActorActionExec { Actor: var actor }))
		{
			return false;
		}
		if (actor == null)
		{
			return false;
		}
		if (!_0024nZA(actor, p2))
		{
			return false;
		}
		p3 = actor._0024YJC();
		return true;
	}

	private bool _0024tZA(BattleEvent p1, ConfigDataFaBaoEnergyRecoverRuleInfo p2, ref int p3)
	{
		if (!(p1 is BattleEventTeleportToFar { Actor: var actor } battleEventTeleportToFar))
		{
			return false;
		}
		if (actor == null)
		{
			return false;
		}
		if (!_0024nZA(actor, p2))
		{
			return false;
		}
		int count = battleEventTeleportToFar.TeleportToFarInfo.m_path.Count;
		if (count == 0)
		{
			p3 = 0;
		}
		else
		{
			p3 = count - 1;
		}
		return true;
	}

	private bool _0024TZA(BattleEvent p1, ConfigDataFaBaoEnergyRecoverRuleInfo p2, ref int p3)
	{
		if (_0024uZA(p1, p2, ref p3))
		{
			return true;
		}
		if (_0024UZA(p1, p2, ref p3))
		{
			return true;
		}
		return false;
	}

	private bool _0024uZA(BattleEvent p1, ConfigDataFaBaoEnergyRecoverRuleInfo p2, ref int p3)
	{
		if (!(p1 is BattleEventOnActorActionExec { Actor: var actor }))
		{
			return false;
		}
		if (actor == null)
		{
			return false;
		}
		if (!_0024nZA(actor, p2))
		{
			return false;
		}
		MovePassThroughInfo movePassThroughInfo = m_compFight._0024Rad();
		if (movePassThroughInfo == null || movePassThroughInfo.m_actorId != actor._0024wgC())
		{
			return false;
		}
		p3 = movePassThroughInfo.m_passThroughEnemyCount;
		return true;
	}

	private bool _0024UZA(BattleEvent p1, ConfigDataFaBaoEnergyRecoverRuleInfo p2, ref int p3)
	{
		if (!(p1 is BattleEventTeleportToFar { Actor: var actor } battleEventTeleportToFar))
		{
			return false;
		}
		if (actor == null)
		{
			return false;
		}
		if (!_0024nZA(actor, p2))
		{
			return false;
		}
		p3 = battleEventTeleportToFar.TeleportToFarInfo.m_passThroughEnemyCount;
		return true;
	}

	private BattleTeamBase _0024vZA()
	{
		return _0024nw._0024LVC(ControllerId.ControllerId_AttackPlayer0);
	}
}
