using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufExtraSkillListActionEnd : ActorBufTriggerable
{
	public ActorBufExtraSkillListActionEnd(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024ikC()
	{
		if (m_owner._0024GFC() is BattleTeamPlayer battleTeamPlayer)
		{
			string text = battleTeamPlayer._0024EIA();
			IBattleActorEnv battleActorEnv = _0024El();
			DebugUtility._0024qdb("ActorBufExtraSkillListActionEnd trigger, actorId:{0}, pos:{1}, playerCtx:{2}, sessionId:{3}, randomSeed:{4}, lastResult:{5}", m_owner._0024AFC(), m_owner._0024SFC(), text, battleActorEnv._0024Hed(), battleActorEnv._0024hed(), battleActorEnv._0024Ged());
		}
		int num = Config.FuncParams.get_Item(0);
		int num2 = Config.FuncParams.get_Item(Config.FuncParams.Count - 1);
		ActorBufBase actorBufBase = null;
		List<int> range;
		if (num2 == 1)
		{
			range = Config.FuncParams.GetRange(1, Config.FuncParams.Count - 2);
			actorBufBase = this;
		}
		else
		{
			range = Config.FuncParams.GetRange(1, Config.FuncParams.Count - 1);
		}
		m_owner._0024sI(num, range, actorBufBase);
	}
}
