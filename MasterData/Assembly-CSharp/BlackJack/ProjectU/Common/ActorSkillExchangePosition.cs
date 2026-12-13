using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillExchangePosition : ActorSkillNonNormalAttackBase
{
	public ActorSkillExchangePosition(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
	}

	protected override void _0024WoC()
	{
		if (_0024yfA() > 0)
		{
			m_skillPipeTargetList.Add(m_skillPipeSelectGrid._0024NH());
		}
		else
		{
			m_skillPipeTargetList.Add(m_skillPipeSelectGrid._0024jH());
		}
	}

	protected override bool _0024JoC(BattleGrid _1)
	{
		if (!base._0024JoC(_1))
		{
			return false;
		}
		BattleGrid battleGrid = m_owner._0024WbC();
		BattleActorChar battleActorChar = null;
		int num = _0024yfA();
		if (num > 0)
		{
			if (battleGrid._0024NH() != null)
			{
				return false;
			}
			BattleActorFacilitie battleActorFacilitie = _1._0024NH();
			if (battleActorFacilitie == null || battleActorFacilitie.FacilitieId != num || battleActorFacilitie._0024yBA())
			{
				return false;
			}
			if (_1._0024jH() != null)
			{
				return false;
			}
			battleActorChar = battleActorFacilitie;
		}
		else
		{
			battleActorChar = _1._0024jH();
		}
		BattleGrid battleGrid2 = battleActorChar._0024WbC();
		if (m_env._0024zpC(battleActorChar))
		{
			if (battleActorChar._0024FcC(FightLogicFlag.FightLogicFlag_BanTeleportPostive))
			{
				return false;
			}
		}
		else if (battleActorChar._0024FcC(FightLogicFlag.FightLogicFlag_BanTeleportNegative) || battleActorChar._0024FcC(FightLogicFlag.FightLogicFlag_BanEnemyTeleport))
		{
			return false;
		}
		if (!battleGrid._0024FH(battleActorChar._0024jI(), _1: true))
		{
			return false;
		}
		if (!battleGrid2._0024FH(m_charOwner._0024jI(), _1: true))
		{
			return false;
		}
		return true;
	}

	protected override void _0024IoC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		IBattleActorEnv battleActorEnv = _0024TdA();
		BattleActorChar charOwner = m_charOwner;
		BattleActorChar battleActorChar = _0024oeA() as BattleActorChar;
		BattleGrid battleGrid = charOwner._0024WbC();
		BattleGrid battleGrid2 = battleActorChar._0024WbC();
		battleActorEnv._0024dZC(charOwner, Grid2D.Null);
		battleActorEnv._0024dZC(battleActorChar, Grid2D.Null);
		battleActorEnv._0024dZC(charOwner, battleActorChar._0024pbC());
		battleActorEnv._0024dZC(battleActorChar, battleGrid._0024dH());
		_0024KeA(charOwner);
		_0024KeA(battleActorChar);
		if (battleActorChar._0024oeC() && battleActorChar is BattleActorFacilitie battleActorFacilitie)
		{
			battleActorFacilitie._0024QBA(battleGrid);
		}
		m_owner._0024bab();
		ActionProcessAttackBase actionProcessAttackBase = _0024xOC();
		actionProcessAttackBase._0024KZA(m_owner._0024EbC());
		m_owner._0024yZA(m_owner, actionProcessAttackBase?.m_id ?? 0, 0, battleGrid2._0024dH(), battleActorChar, battleGrid._0024dH());
		battleActorEnv._0024bab();
	}

	protected int _0024yfA()
	{
		if (m_conf.FuncParams.Count > 0)
		{
			return m_conf.FuncParams.get_Item(0);
		}
		return 0;
	}
}
