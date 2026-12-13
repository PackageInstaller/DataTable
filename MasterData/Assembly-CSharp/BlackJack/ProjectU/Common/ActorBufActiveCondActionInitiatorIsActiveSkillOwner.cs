using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondActionInitiatorIsActiveSkillOwner : ActorBufActiveCondBase
{
	private readonly bool _0024jg;

	public ActorBufActiveCondActionInitiatorIsActiveSkillOwner(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024jg = _1.CondParam1 > 0;
	}

	public override bool _0024EkC(ActorBufBase _1)
	{
		if (_1 == null)
		{
			DebugUtility._0024rdb("ActorBufActiveCondActionInitiatorIsActiveSkillOwner: 1");
			return false;
		}
		if (_1._0024El()._0024iDd() == null)
		{
			return false;
		}
		if (_1._0024al() == null)
		{
			DebugUtility._0024rdb("ActorBufActiveCondActionInitiatorIsActiveSkillOwner: 2 " + _1._0024wK());
			return false;
		}
		FightCtx fightCtx = _1._0024al()._0024kgC();
		if (fightCtx == null)
		{
			DebugUtility._0024rdb("ActorBufActiveCondActionInitiatorIsActiveSkillOwner: 3 " + _1._0024wK());
			return false;
		}
		if (fightCtx.CurStage != BattleActionStage.AfterCastSkill && fightCtx.CurStage != BattleActionStage.PostActionExec && fightCtx.CurStage != BattleActionStage.ActionEnd)
		{
			return false;
		}
		if (fightCtx.ActiveSkill == null)
		{
			DebugUtility._0024rdb("ActorBufActiveCondActionInitiatorIsActiveSkillOwner: 4 " + _1._0024wK());
			return false;
		}
		if (!_0024jg && fightCtx.ActiveSkill._0024LSC())
		{
			return false;
		}
		return _1._0024El()._0024iDd() == fightCtx.ActiveSkill._0024ysC();
	}
}
