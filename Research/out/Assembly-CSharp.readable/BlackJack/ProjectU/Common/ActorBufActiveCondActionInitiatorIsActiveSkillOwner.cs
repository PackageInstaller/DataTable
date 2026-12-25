using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondActionInitiatorIsActiveSkillOwner : ActorBufActiveCondBase
{
	private readonly bool _0024jg;

	public ActorBufActiveCondActionInitiatorIsActiveSkillOwner(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024jg = p1.CondParam1 > 0;
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		if (p1 == null)
		{
			DebugUtility._0024WDb("ActorBufActiveCondActionInitiatorIsActiveSkillOwner: 1");
			return false;
		}
		if (p1._0024El()._0024kEd() == null)
		{
			return false;
		}
		if (p1._0024al() == null)
		{
			DebugUtility._0024WDb("ActorBufActiveCondActionInitiatorIsActiveSkillOwner: 2 " + p1._0024wK());
			return false;
		}
		FightCtx fightCtx = p1._0024al()._0024ghC();
		if (fightCtx == null)
		{
			DebugUtility._0024WDb("ActorBufActiveCondActionInitiatorIsActiveSkillOwner: 3 " + p1._0024wK());
			return false;
		}
		if (fightCtx.CurStage != BattleActionStage.AfterCastSkill && fightCtx.CurStage != BattleActionStage.PostActionExec && fightCtx.CurStage != BattleActionStage.ActionEnd)
		{
			return false;
		}
		if (fightCtx.ActiveSkill == null)
		{
			DebugUtility._0024WDb("ActorBufActiveCondActionInitiatorIsActiveSkillOwner: 4 " + p1._0024wK());
			return false;
		}
		if (!_0024jg && fightCtx.ActiveSkill._0024kTC())
		{
			return false;
		}
		return p1._0024El()._0024kEd() == fightCtx.ActiveSkill._0024WtC();
	}
}
