using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondDissatisfyCareerAttackFast : ActorBufActiveCondBase
{
	public ActorBufActiveCondDissatisfyCareerAttackFast(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		if (p1._0024El()._0024Wed() == null)
		{
			return false;
		}
		ActorSkillBase activeSkill = p1._0024El()._0024Wed().ActiveSkill;
		BattleActorChar battleActorChar = ((activeSkill != null) ? (activeSkill._0024WtC() as BattleActorChar) : null);
		if (battleActorChar == null)
		{
			return false;
		}
		if (battleActorChar == p1._0024al())
		{
			p1._0024El()._0024Nfd($"ActorBufActiveCondDissatisfyCareerAttackFast attacker={battleActorChar._0024wgC()} is bufOwner");
			return false;
		}
		BattleActorChar battleActorChar2 = activeSkill._0024qeA();
		if (battleActorChar2 == null)
		{
			p1._0024El()._0024Nfd($"ActorBufActiveCondDissatisfyCareerAttackFast attacker={battleActorChar._0024wgC()} target==null");
			return false;
		}
		BattleActorChar battleActorChar3 = p1._0024al();
		BattleActorChar battleActorChar4 = p1._0024El()._0024Lgd();
		BattleActorChar battleActorChar5 = p1._0024El()._0024Wed().ActiveSkill._0024qDA();
		bool flag = false;
		Grid2D grid2D;
		if (battleActorChar3 == battleActorChar4)
		{
			grid2D = battleActorChar5._0024GGC();
			flag = true;
		}
		else
		{
			grid2D = battleActorChar2._0024GGC();
		}
		if (!battleActorChar._0024Hi() && !battleActorChar2._0024Hi())
		{
			ConfigDataCareerShowInfo careerShowInfo = ConfigDataLoader.Instance.GetCareerShowInfo(battleActorChar._0024ZgC());
			bool num = careerShowInfo != null && !careerShowInfo.IsMelee;
			bool flag2 = ConfigDataLoader.Instance.GetCareerShowInfo(battleActorChar2._0024ZgC())?.IsMelee ?? false;
			if ((num & flag2) && Grid2D._0024gFb(battleActorChar._0024GGC(), grid2D) <= 1)
			{
				if (flag)
				{
					string p2 = $"ActorBufActiveCondDissatisfyCareerAttackFast attacker={battleActorChar._0024wgC()} target={battleActorChar2._0024wgC()} cooperateTarget={battleActorChar5._0024wgC()} owner={battleActorChar3._0024wgC()} targetLocation={grid2D} attackerLocation={battleActorChar._0024GGC()} OwnerLocation={battleActorChar3._0024GGC()}\r\n";
					p1._0024El()._0024Nfd(p2);
				}
				return false;
			}
		}
		return true;
	}
}
