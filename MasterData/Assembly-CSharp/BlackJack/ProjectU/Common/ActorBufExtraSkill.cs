using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufExtraSkill : ActorBufTriggerable
{
	public ActorBufExtraSkill(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024ikC()
	{
		if (m_owner._0024GFC() is BattleTeamPlayer battleTeamPlayer)
		{
			string text = battleTeamPlayer._0024EIA();
			IBattleActorEnv battleActorEnv = _0024El();
			DebugUtility._0024qdb("ActorBufExtraSkill trigger, actorId:{0}, pos:{1}, playerCtx:{2}, sessionId:{3}, randomSeed:{4}, lastResult:{5}", m_owner._0024AFC(), m_owner._0024SFC(), text, battleActorEnv._0024Hed(), battleActorEnv._0024hed(), battleActorEnv._0024Ged());
		}
		m_owner._0024RI(m_confInfo.FuncParams.get_Item(0), new int[1] { m_confInfo.FuncParams.get_Item(1) });
	}
}
