using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondDissatisfyCareerAttackFast : ActorBufActiveCondBase
{
	public ActorBufActiveCondDissatisfyCareerAttackFast(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
	}

	public override bool _0024iFC(ActorBufBase _1)
	{
		if (_1._0024El()._0024SYC() == null)
		{
			return false;
		}
		ActorSkillBase activeSkill = _1._0024El()._0024SYC().ActiveSkill;
		BattleActorChar battleActorChar = ((activeSkill != null) ? (activeSkill._0024boC() as BattleActorChar) : null);
		if (battleActorChar == null)
		{
			return false;
		}
		if (battleActorChar == _1._0024al())
		{
			_1._0024El()._0024JZC($"ActorBufActiveCondDissatisfyCareerAttackFast attacker={battleActorChar._0024EbC()} is bufOwner");
			return false;
		}
		BattleActorChar battleActorChar2 = activeSkill._0024NeA();
		if (battleActorChar2 == null)
		{
			_1._0024El()._0024JZC($"ActorBufActiveCondDissatisfyCareerAttackFast attacker={battleActorChar._0024EbC()} target==null");
			return false;
		}
		BattleActorChar battleActorChar3 = _1._0024al();
		BattleActorChar battleActorChar4 = _1._0024El()._0024HAd();
		BattleActorChar battleActorChar5 = _1._0024El()._0024SYC().ActiveSkill._0024NDA();
		bool flag = false;
		Grid2D grid2D;
		if (battleActorChar3 == battleActorChar4)
		{
			grid2D = battleActorChar5._0024pbC();
			flag = true;
		}
		else
		{
			grid2D = battleActorChar2._0024pbC();
		}
		if (!battleActorChar._0024Hi() && !battleActorChar2._0024Hi())
		{
			ConfigDataCareerShowInfo careerShowInfo = ConfigDataLoader.Instance.GetCareerShowInfo(battleActorChar._0024ibC());
			bool num = careerShowInfo != null && !careerShowInfo.IsMelee;
			bool flag2 = ConfigDataLoader.Instance.GetCareerShowInfo(battleActorChar2._0024ibC())?.IsMelee ?? false;
			if ((num & flag2) && Grid2D._0024YEb(battleActorChar._0024pbC(), grid2D) <= 1)
			{
				if (flag)
				{
					string text = $"ActorBufActiveCondDissatisfyCareerAttackFast attacker={battleActorChar._0024EbC()} target={battleActorChar2._0024EbC()} cooperateTarget={battleActorChar5._0024EbC()} owner={battleActorChar3._0024EbC()} targetLocation={grid2D} attackerLocation={battleActorChar._0024pbC()} OwnerLocation={battleActorChar3._0024pbC()}\r\n";
					_1._0024El()._0024JZC(text);
				}
				return false;
			}
		}
		return true;
	}
}
