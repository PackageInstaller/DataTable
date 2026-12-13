using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondActorSignRestraint : ActorBufActiveCondWithActionCtx
{
	private readonly int _0024qg;

	public ActorBufActiveCondActorSignRestraint(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024qg = _1.CondParam1;
	}

	public override bool _0024iFC(ActorBufBase _1)
	{
		if (!base._0024iFC(_1))
		{
			return false;
		}
		ActorSkillBase actorSkillBase = _1._0024el();
		if (actorSkillBase == null)
		{
			return false;
		}
		if (_1._0024al() == actorSkillBase._0024boC())
		{
			ActorSign actorSign = actorSkillBase._0024kCA();
			foreach (BattleActorBase item in actorSkillBase._0024ZeA())
			{
				ActorSign actorSign2 = item._0024gbC();
				if (ActorSignMultHelper.GetActorSignRestraint(actorSign, actorSign2) == _0024qg)
				{
					return true;
				}
			}
		}
		else
		{
			ActorSign actorSign3 = _1._0024al()._0024gbC();
			ActorSign actorSign4 = actorSkillBase._0024kCA();
			if (ActorSignMultHelper.GetActorSignRestraint(actorSign3, actorSign4) == _0024qg)
			{
				return true;
			}
		}
		return false;
	}
}
