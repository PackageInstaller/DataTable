using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondDissatisfyCareerAttackFast : ActorBufActiveCondBase
{
	public ActorBufActiveCondDissatisfyCareerAttackFast(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
	}

	public override bool _0024EkC(ActorBufBase _1)
	{
		if (_1._0024El()._0024Udd() == null)
		{
			return false;
		}
		ActorSkillBase activeSkill = _1._0024El()._0024Udd().ActiveSkill;
		BattleActorChar battleActorChar = ((activeSkill != null) ? (activeSkill._0024ysC() as BattleActorChar) : null);
		if (battleActorChar == null)
		{
			return false;
		}
		if (battleActorChar == _1._0024al())
		{
			_1._0024El()._0024Led($"ActorBufActiveCondDissatisfyCareerAttackFast attacker={battleActorChar._0024AFC()} is bufOwner");
			return false;
		}
		BattleActorChar battleActorChar2 = activeSkill._0024LeA();
		if (battleActorChar2 == null)
		{
			_1._0024El()._0024Led($"ActorBufActiveCondDissatisfyCareerAttackFast attacker={battleActorChar._0024AFC()} target==null");
			return false;
		}
		BattleActorChar battleActorChar3 = _1._0024al();
		BattleActorChar battleActorChar4 = _1._0024El()._0024Jfd();
		BattleActorChar battleActorChar5 = _1._0024El()._0024Udd().ActiveSkill._0024LDA();
		bool flag = false;
		Grid2D grid2D;
		if (battleActorChar3 == battleActorChar4)
		{
			grid2D = battleActorChar5._0024lFC();
			flag = true;
		}
		else
		{
			grid2D = battleActorChar2._0024lFC();
		}
		if (!battleActorChar._0024Hi() && !battleActorChar2._0024Hi())
		{
			ConfigDataCareerShowInfo careerShowInfo = ConfigDataLoader.Instance.GetCareerShowInfo(battleActorChar._0024eFC());
			bool num = careerShowInfo != null && !careerShowInfo.IsMelee;
			bool flag2 = ConfigDataLoader.Instance.GetCareerShowInfo(battleActorChar2._0024eFC())?.IsMelee ?? false;
			if ((num & flag2) && Grid2D._0024afb(battleActorChar._0024lFC(), grid2D) <= 1)
			{
				if (flag)
				{
					string text = $"ActorBufActiveCondDissatisfyCareerAttackFast attacker={battleActorChar._0024AFC()} target={battleActorChar2._0024AFC()} cooperateTarget={battleActorChar5._0024AFC()} owner={battleActorChar3._0024AFC()} targetLocation={grid2D} attackerLocation={battleActorChar._0024lFC()} OwnerLocation={battleActorChar3._0024lFC()}\r\n";
					_1._0024El()._0024Led(text);
				}
				return false;
			}
		}
		return true;
	}
}
