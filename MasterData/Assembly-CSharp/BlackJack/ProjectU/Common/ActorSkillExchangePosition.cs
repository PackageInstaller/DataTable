using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillExchangePosition : ActorSkillNonNormalAttackBase
{
	public ActorSkillExchangePosition(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
	}

	protected override void _0024tSC()
	{
		if (_0024wfA() > 0)
		{
			m_skillPipeTargetList.Add(m_skillPipeSelectGrid._0024oH());
		}
		else
		{
			m_skillPipeTargetList.Add(m_skillPipeSelectGrid._0024JH());
		}
	}

	protected override bool _0024GSC(BattleGrid _1)
	{
		if (!base._0024GSC(_1))
		{
			return false;
		}
		BattleGrid battleGrid = m_owner._0024SFC();
		BattleActorChar battleActorChar = null;
		int num = _0024wfA();
		if (num > 0)
		{
			if (battleGrid._0024oH() != null)
			{
				return false;
			}
			BattleActorFacilitie battleActorFacilitie = _1._0024oH();
			if (battleActorFacilitie == null || battleActorFacilitie.FacilitieId != num || battleActorFacilitie._0024VBA())
			{
				return false;
			}
			if (_1._0024JH() != null)
			{
				return false;
			}
			battleActorChar = battleActorFacilitie;
		}
		else
		{
			battleActorChar = _1._0024JH();
		}
		BattleGrid battleGrid2 = battleActorChar._0024SFC();
		if (m_env._0024VTC(battleActorChar))
		{
			if (battleActorChar._0024bGC(FightLogicFlag.FightLogicFlag_BanTeleportPostive))
			{
				return false;
			}
		}
		else if (battleActorChar._0024bGC(FightLogicFlag.FightLogicFlag_BanTeleportNegative) || battleActorChar._0024bGC(FightLogicFlag.FightLogicFlag_BanEnemyTeleport))
		{
			return false;
		}
		if (!battleGrid._0024gH(battleActorChar._0024jI(), _1: true))
		{
			return false;
		}
		if (!battleGrid2._0024gH(m_charOwner._0024jI(), _1: true))
		{
			return false;
		}
		return true;
	}

	protected override void _0024FSC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		IBattleActorEnv battleActorEnv = _0024rdA();
		BattleActorChar charOwner = m_charOwner;
		BattleActorChar battleActorChar = _0024meA() as BattleActorChar;
		BattleGrid battleGrid = charOwner._0024SFC();
		BattleGrid battleGrid2 = battleActorChar._0024SFC();
		battleActorEnv._0024fed(charOwner, Grid2D.Null);
		battleActorEnv._0024fed(battleActorChar, Grid2D.Null);
		battleActorEnv._0024fed(charOwner, battleActorChar._0024lFC());
		battleActorEnv._0024fed(battleActorChar, battleGrid._0024DH());
		_0024IeA(charOwner);
		_0024IeA(battleActorChar);
		if (battleActorChar._0024JIC() && battleActorChar is BattleActorFacilitie battleActorFacilitie)
		{
			battleActorFacilitie._0024oBA(battleGrid);
		}
		m_owner._0024Cab();
		ActionProcessAttackBase actionProcessAttackBase = _0024TtC();
		actionProcessAttackBase._0024mZA(m_owner._0024AFC());
		m_owner._0024ZZA(m_owner, actionProcessAttackBase?.m_id ?? 0, 0, battleGrid2._0024DH(), battleActorChar, battleGrid._0024DH());
		battleActorEnv._0024Cab();
	}

	protected int _0024wfA()
	{
		if (m_conf.FuncParams.Count > 0)
		{
			return m_conf.FuncParams.get_Item(0);
		}
		return 0;
	}
}
