using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondTargetCareer : ActorBufActiveCondWithActionCtx
{
	private readonly CareerType _0024Th;

	public ActorBufActiveCondTargetCareer(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024Th = (CareerType)_1.CondParam1;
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
		if (actorSkillBase._0024XeA().Count == 0)
		{
			return false;
		}
		BattleActorBase battleActorBase = ((_1._0024al() == actorSkillBase._0024ysC()) ? actorSkillBase._0024XeA().First() : actorSkillBase._0024ysC());
		if (battleActorBase != null)
		{
			return battleActorBase._0024eFC() == _0024Th;
		}
		return false;
	}
}
