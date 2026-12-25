using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondTargetCareer : ActorBufActiveCondWithActionCtx
{
	private readonly CareerType _0024Th;

	public ActorBufActiveCondTargetCareer(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024Th = (CareerType)p1.CondParam1;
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
		if (actorSkillBase._0024cEA().Count == 0)
		{
			return false;
		}
		BattleActorBase battleActorBase = ((p1._0024al() == actorSkillBase._0024WtC()) ? actorSkillBase._0024cEA().First() : actorSkillBase._0024WtC());
		if (battleActorBase != null)
		{
			return battleActorBase._0024ZgC() == _0024Th;
		}
		return false;
	}
}
