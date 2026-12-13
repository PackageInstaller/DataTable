using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondIsSkillTarget : ActorBufActiveCondWithActionCtx
{
	private readonly int _0024PG;

	public ActorBufActiveCondIsSkillTarget(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024PG = _1.CondParam1;
	}

	public override bool _0024iFC(ActorBufBase _1)
	{
		if (!base._0024iFC(_1))
		{
			return false;
		}
		ActorSkillBase activeSkill = _0024tj().ActiveSkill;
		if (activeSkill == null)
		{
			return false;
		}
		BattleActorBase item = _0024Zj(_1);
		return activeSkill._0024ZeA().Contains(item);
	}

	private BattleActorBase _0024Zj(ActorBufBase _1)
	{
		if (_0024PG == 1)
		{
			return _1._0024bl();
		}
		return _1._0024al();
	}
}
