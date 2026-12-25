using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondActorSignRestraint : ActorBufActiveCondWithActionCtx
{
	private readonly int _0024qg;

	public ActorBufActiveCondActorSignRestraint(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024qg = p1.CondParam1;
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		if (!base._0024clC(p1))
		{
			return false;
		}
		ActorSkillBase actorSkillBase = p1._0024el();
		if (actorSkillBase == null)
		{
			return false;
		}
		if (p1._0024al() == actorSkillBase._0024WtC())
		{
			ActorSign p2 = actorSkillBase._0024MCA();
			foreach (BattleActorBase item in actorSkillBase._0024cEA())
			{
				ActorSign p3 = item._0024XgC();
				if (ActorSignMultHelper.GetActorSignRestraint(p2, p3) == _0024qg)
				{
					return true;
				}
			}
		}
		else
		{
			ActorSign p4 = p1._0024al()._0024XgC();
			ActorSign p5 = actorSkillBase._0024MCA();
			if (ActorSignMultHelper.GetActorSignRestraint(p4, p5) == _0024qg)
			{
				return true;
			}
		}
		return false;
	}
}
