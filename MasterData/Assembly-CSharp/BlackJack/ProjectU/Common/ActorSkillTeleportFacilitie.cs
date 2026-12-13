using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillTeleportFacilitie : ActorSkillTeleport
{
	public ActorSkillTeleportFacilitie(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
	}

	protected override bool _0024loC(BattleGrid _1, BattleActorBase _1, BattleGrid _1 = null)
	{
		if (!base._0024loC(_1, _1, _1))
		{
			return false;
		}
		if (!(_1 is BattleActorFacilitie battleActorFacilitie))
		{
			return false;
		}
		IBattleCompMap battleCompMap = ((IBattleCompOwner)_0024TdA())._0024OyC();
		if (!BattleCompActorContainer._0024ZIA(BattleDir.BattleDir_Up, _1._0024dH(), battleActorFacilitie.Config, null, battleCompMap, null, battleActorFacilitie._0024DbC(), battleActorFacilitie.Master))
		{
			return false;
		}
		return true;
	}

	protected override bool _0024SpC(BattleActorBase _1)
	{
		if (!base._0024SpC(_1))
		{
			return false;
		}
		if (!(_1 is BattleActorFacilitie battleActorFacilitie))
		{
			return false;
		}
		return _0024ygA() >= battleActorFacilitie.Config.Priority;
	}

	protected override BattleActorChar _0024tpC(BattleGrid _1)
	{
		return _1._0024NH();
	}

	protected override void _0024TpC(BattleActorBase _1, BattleGrid _1, BattleGrid _1, int _1)
	{
		if (_1 is BattleActorFacilitie battleActorFacilitie)
		{
			battleActorFacilitie._0024QBA(_1);
		}
	}

	protected override BattleGrid _0024koC(BattleGrid _1)
	{
		return m_owner._0024WbC();
	}

	protected int _0024ygA()
	{
		if (m_conf.FuncParams.Count > 0)
		{
			return m_conf.FuncParams.get_Item(0);
		}
		return int.MaxValue;
	}
}
