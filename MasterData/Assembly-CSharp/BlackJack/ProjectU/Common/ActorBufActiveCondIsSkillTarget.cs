using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondIsSkillTarget : ActorBufActiveCondWithActionCtx
{
	private readonly int _0024PG;

	public ActorBufActiveCondIsSkillTarget(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024PG = p1.CondParam1;
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		if (!base._0024clC(p1))
		{
			return false;
		}
		ActorSkillBase activeSkill = _0024tj().ActiveSkill;
		if (activeSkill == null)
		{
			return false;
		}
		BattleActorBase item = _0024Zj(p1);
		return activeSkill._0024cEA().Contains(item);
	}

	private BattleActorBase _0024Zj(ActorBufBase p1)
	{
		if (_0024PG == 1)
		{
			return p1._0024bl();
		}
		return p1._0024al();
	}
}
