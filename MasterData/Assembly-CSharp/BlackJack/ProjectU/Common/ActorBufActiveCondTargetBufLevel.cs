using System.Linq;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondTargetBufLevel : ActorBufActiveCondWithActionCtx
{
	public ActorBufActiveCondTargetBufLevel(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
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
			int p2 = 0;
			ActorBufBase actorBufBase = battleActorBase._0024ihC(m_conf.CondParam1);
			if (actorBufBase != null)
			{
				p2 = actorBufBase._0024xK();
			}
			return PropertyCompare._0024Mf((PropertyCompare.CompareOperator)m_conf.CondParam2, p2, m_conf.CondParam3);
		}
		return false;
	}
}
