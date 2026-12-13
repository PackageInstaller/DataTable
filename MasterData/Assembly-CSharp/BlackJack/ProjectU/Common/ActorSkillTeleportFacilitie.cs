using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillTeleportFacilitie : ActorSkillTeleport
{
	public ActorSkillTeleportFacilitie(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
	}

	protected override bool _0024iSC(BattleGrid _1, BattleActorBase _1, BattleGrid _1 = null)
	{
		if (!base._0024iSC(_1, _1, _1))
		{
			return false;
		}
		if (!(_1 is BattleActorFacilitie battleActorFacilitie))
		{
			return false;
		}
		IBattleCompMap battleCompMap = ((IBattleCompOwner)_0024rdA())._0024QCd();
		if (!BattleCompActorContainer._0024ejA(BattleDir.BattleDir_Up, _1._0024DH(), battleActorFacilitie.Config, null, battleCompMap, null, battleActorFacilitie._0024ZfC(), battleActorFacilitie.Master))
		{
			return false;
		}
		return true;
	}

	protected override bool _0024pTC(BattleActorBase _1)
	{
		if (!base._0024pTC(_1))
		{
			return false;
		}
		if (!(_1 is BattleActorFacilitie battleActorFacilitie))
		{
			return false;
		}
		return _0024vgA() >= battleActorFacilitie.Config.Priority;
	}

	protected override BattleActorChar _0024PTC(BattleGrid _1)
	{
		return _1._0024oH();
	}

	protected override void _0024qTC(BattleActorBase _1, BattleGrid _1, BattleGrid _1, int _1)
	{
		if (_1 is BattleActorFacilitie battleActorFacilitie)
		{
			battleActorFacilitie._0024oBA(_1);
		}
	}

	protected override BattleGrid _0024hSC(BattleGrid _1)
	{
		return m_owner._0024SFC();
	}

	protected int _0024vgA()
	{
		if (m_conf.FuncParams.Count > 0)
		{
			return m_conf.FuncParams.get_Item(0);
		}
		return int.MaxValue;
	}
}
