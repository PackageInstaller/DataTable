using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillTeleportFacilitie : ActorSkillTeleport
{
	public ActorSkillTeleportFacilitie(ConfigDataSkillInfo p1, ISkillEnv p2)
		: base(p1, p2)
	{
	}

	protected override bool _0024GTC(BattleGrid p1, BattleActorBase p2, BattleGrid p3 = null)
	{
		if (!base._0024GTC(p1, p2, p3))
		{
			return false;
		}
		if (!(p2 is BattleActorFacilitie battleActorFacilitie))
		{
			return false;
		}
		IBattleCompMap p4 = ((IBattleCompOwner)_0024wdA())._0024SDd();
		if (!BattleCompActorContainer._0024ujA(BattleDir.BattleDir_Up, p1._0024DH(), battleActorFacilitie.Config, null, p4, null, battleActorFacilitie._0024vgC(), battleActorFacilitie.Master))
		{
			return false;
		}
		return true;
	}

	protected override bool _0024PUC(BattleActorBase p1)
	{
		if (!base._0024PUC(p1))
		{
			return false;
		}
		if (!(p1 is BattleActorFacilitie battleActorFacilitie))
		{
			return false;
		}
		return _0024JGA() >= battleActorFacilitie.Config.Priority;
	}

	protected override BattleActorChar _0024qUC(BattleGrid p1)
	{
		return p1._0024oH();
	}

	protected override void _0024QUC(BattleActorBase p1, BattleGrid p2, BattleGrid p3, int p4)
	{
		if (p1 is BattleActorFacilitie battleActorFacilitie)
		{
			battleActorFacilitie._0024tBA(p3);
		}
	}

	protected override BattleGrid _0024FTC(BattleGrid p1)
	{
		return m_owner._0024oGC();
	}

	protected int _0024JGA()
	{
		if (m_conf.FuncParams.Count > 0)
		{
			return m_conf.FuncParams.get_Item(0);
		}
		return int.MaxValue;
	}
}
