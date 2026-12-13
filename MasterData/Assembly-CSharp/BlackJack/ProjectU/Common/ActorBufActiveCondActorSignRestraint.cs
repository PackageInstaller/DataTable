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

	public override bool _0024EkC(ActorBufBase _1)
	{
		if (!base._0024EkC(_1))
		{
			return false;
		}
		ActorSkillBase actorSkillBase = _1._0024el();
		if (actorSkillBase == null)
		{
			return false;
		}
		if (_1._0024al() == actorSkillBase._0024ysC())
		{
			ActorSign actorSign = actorSkillBase._0024HCA();
			foreach (BattleActorBase item in actorSkillBase._0024XeA())
			{
				ActorSign actorSign2 = item._0024cFC();
				if (ActorSignMultHelper.GetActorSignRestraint(actorSign, actorSign2) == _0024qg)
				{
					return true;
				}
			}
		}
		else
		{
			ActorSign actorSign3 = _1._0024al()._0024cFC();
			ActorSign actorSign4 = actorSkillBase._0024HCA();
			if (ActorSignMultHelper.GetActorSignRestraint(actorSign3, actorSign4) == _0024qg)
			{
				return true;
			}
		}
		return false;
	}
}
