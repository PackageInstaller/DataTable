using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondTargetGender : ActorBufActiveCondWithActionCtx
{
	private readonly ActorGender _0024Wh;

	public ActorBufActiveCondTargetGender(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024Wh = (ActorGender)_1.CondParam1;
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
		bool flag = _1._0024al() == actorSkillBase._0024ysC();
		if (actorSkillBase._0024XeA().Count == 0)
		{
			return false;
		}
		BattleActorBase battleActorBase = (flag ? actorSkillBase._0024XeA().First() : actorSkillBase._0024ysC());
		if (battleActorBase != null)
		{
			return battleActorBase._0024DFC() == _0024Wh;
		}
		return false;
	}
}
