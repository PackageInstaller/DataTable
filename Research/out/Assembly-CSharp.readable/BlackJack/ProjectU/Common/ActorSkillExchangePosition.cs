using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillExchangePosition : ActorSkillNonNormalAttackBase
{
	public ActorSkillExchangePosition(ConfigDataSkillInfo p1, ISkillEnv p2)
		: base(p1, p2)
	{
	}

	protected override void _0024tTC()
	{
		if (_0024BFA() > 0)
		{
			m_skillPipeTargetList.Add(m_skillPipeSelectGrid._0024oH());
		}
		else
		{
			m_skillPipeTargetList.Add(m_skillPipeSelectGrid._0024JH());
		}
	}

	protected override bool _0024fTC(BattleGrid p1)
	{
		if (!base._0024fTC(p1))
		{
			return false;
		}
		BattleGrid battleGrid = m_owner._0024oGC();
		BattleActorChar battleActorChar = null;
		int num = _0024BFA();
		if (num > 0)
		{
			if (battleGrid._0024oH() != null)
			{
				return false;
			}
			BattleActorFacilitie battleActorFacilitie = p1._0024oH();
			if (battleActorFacilitie == null || battleActorFacilitie.FacilitieId != num || battleActorFacilitie._0024AcA())
			{
				return false;
			}
			if (p1._0024JH() != null)
			{
				return false;
			}
			battleActorChar = battleActorFacilitie;
		}
		else
		{
			battleActorChar = p1._0024JH();
		}
		BattleGrid battleGrid2 = battleActorChar._0024oGC();
		if (m_env._0024wUC(battleActorChar))
		{
			if (battleActorChar._0024xhC(FightLogicFlag.FightLogicFlag_BanTeleportPostive))
			{
				return false;
			}
		}
		else if (battleActorChar._0024xhC(FightLogicFlag.FightLogicFlag_BanTeleportNegative) || battleActorChar._0024xhC(FightLogicFlag.FightLogicFlag_BanEnemyTeleport))
		{
			return false;
		}
		if (!battleGrid._0024gH(battleActorChar._0024jI(), p2: true))
		{
			return false;
		}
		if (!battleGrid2._0024gH(m_charOwner._0024jI(), p2: true))
		{
			return false;
		}
		return true;
	}

	protected override void _0024eTC(BattleGrid p1, bool p2 = false, List<int> p3 = null)
	{
		IBattleActorEnv battleActorEnv = _0024wdA();
		BattleActorChar charOwner = m_charOwner;
		BattleActorChar battleActorChar = _0024QeA() as BattleActorChar;
		BattleGrid battleGrid = charOwner._0024oGC();
		BattleGrid battleGrid2 = battleActorChar._0024oGC();
		battleActorEnv._0024hfd(charOwner, Grid2D.Null);
		battleActorEnv._0024hfd(battleActorChar, Grid2D.Null);
		battleActorEnv._0024hfd(charOwner, battleActorChar._0024GGC());
		battleActorEnv._0024hfd(battleActorChar, battleGrid._0024DH());
		_0024neA(charOwner);
		_0024neA(battleActorChar);
		if (battleActorChar._0024FJC() && battleActorChar is BattleActorFacilitie battleActorFacilitie)
		{
			battleActorFacilitie._0024tBA(battleGrid);
		}
		m_owner._0024hAb();
		ActionProcessAttackBase actionProcessAttackBase = _0024TuC();
		actionProcessAttackBase._0024Qab(m_owner._0024wgC());
		m_owner._0024eAb(m_owner, actionProcessAttackBase?.m_id ?? 0, 0, battleGrid2._0024DH(), battleActorChar, battleGrid._0024DH());
		battleActorEnv._0024hAb();
	}

	protected int _0024BFA()
	{
		if (m_conf.FuncParams.Count > 0)
		{
			return m_conf.FuncParams.get_Item(0);
		}
		return 0;
	}
}
