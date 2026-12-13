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

	public override bool _0024iFC(ActorBufBase _1)
	{
		if (_1 == null)
		{
			DebugUtility._0024Pdb("ActorBufActiveCondActionInitiatorIsActiveSkillOwner: 1");
			return false;
		}
		if (_1._0024El()._0024gzC() == null)
		{
			return false;
		}
		if (_1._0024al() == null)
		{
			DebugUtility._0024Pdb("ActorBufActiveCondActionInitiatorIsActiveSkillOwner: 2 " + _1._0024wK());
			return false;
		}
		FightCtx fightCtx = _1._0024al()._0024OBC();
		if (fightCtx == null)
		{
			DebugUtility._0024Pdb("ActorBufActiveCondActionInitiatorIsActiveSkillOwner: 3 " + _1._0024wK());
			return false;
		}
		if (fightCtx.CurStage != BattleActionStage.AfterCastSkill && fightCtx.CurStage != BattleActionStage.PostActionExec && fightCtx.CurStage != BattleActionStage.ActionEnd)
		{
			return false;
		}
		if (fightCtx.ActiveSkill == null)
		{
			DebugUtility._0024Pdb("ActorBufActiveCondActionInitiatorIsActiveSkillOwner: 4 " + _1._0024wK());
			return false;
		}
		if (!_0024jg && fightCtx.ActiveSkill._0024OoC())
		{
			return false;
		}
		return _1._0024El()._0024gzC() == fightCtx.ActiveSkill._0024boC();
	}
}
