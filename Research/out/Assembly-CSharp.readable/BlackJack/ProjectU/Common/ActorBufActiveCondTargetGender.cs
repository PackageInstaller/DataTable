using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondTargetGender : ActorBufActiveCondWithActionCtx
{
	private readonly ActorGender _0024Wh;

	public ActorBufActiveCondTargetGender(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024Wh = (ActorGender)p1.CondParam1;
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
		bool flag = p1._0024al() == actorSkillBase._0024WtC();
		if (actorSkillBase._0024cEA().Count == 0)
		{
			return false;
		}
		BattleActorBase battleActorBase = (flag ? actorSkillBase._0024cEA().First() : actorSkillBase._0024WtC());
		if (battleActorBase != null)
		{
			return battleActorBase._0024zgC() == _0024Wh;
		}
		return false;
	}
}
