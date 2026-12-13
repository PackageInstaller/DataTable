using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufExtraSkill : ActorBufTriggerable
{
	public ActorBufExtraSkill(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024LFC()
	{
		if (m_owner._0024KbC() is BattleTeamPlayer battleTeamPlayer)
		{
			string text = battleTeamPlayer._0024IIA();
			IBattleActorEnv battleActorEnv = _0024El();
			DebugUtility._0024Odb("ActorBufExtraSkill trigger, actorId:{0}, pos:{1}, playerCtx:{2}, sessionId:{3}, randomSeed:{4}, lastResult:{5}", m_owner._0024EbC(), m_owner._0024WbC(), text, battleActorEnv._0024FZC(), battleActorEnv._0024fZC(), battleActorEnv._0024EZC());
		}
		m_owner._0024RI(m_confInfo.FuncParams.get_Item(0), new int[1] { m_confInfo.FuncParams.get_Item(1) });
	}
}
