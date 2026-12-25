using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondTargetCamp : ActorBufActiveCondWithActionCtx
{
	private readonly int _0024th;

	public ActorBufActiveCondTargetCamp(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024th = p1.CondParam1;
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
			if (_0024th == 0)
			{
				return BattleTeamTypeRelationship._0024bYA(battleActorBase, p1._0024al());
			}
			if (_0024th == 1)
			{
				return !BattleTeamTypeRelationship._0024bYA(battleActorBase, p1._0024al());
			}
			if (_0024th == 2)
			{
				return p1._0024al()._0024wgC() == battleActorBase.MasterID;
			}
		}
		return false;
	}
}
