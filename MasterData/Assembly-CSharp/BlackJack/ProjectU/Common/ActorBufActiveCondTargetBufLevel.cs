using System.Linq;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondTargetBufLevel : ActorBufActiveCondWithActionCtx
{
	public ActorBufActiveCondTargetBufLevel(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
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
			int num = 0;
			ActorBufBase actorBufBase = battleActorBase._0024mgC(m_conf.CondParam1);
			if (actorBufBase != null)
			{
				num = actorBufBase._0024xK();
			}
			return PropertyCompare._0024Mf((PropertyCompare.CompareOperator)m_conf.CondParam2, num, m_conf.CondParam3);
		}
		return false;
	}
}
