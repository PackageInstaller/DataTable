using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufExtraSkillListActionEnd : ActorBufTriggerable
{
	public ActorBufExtraSkillListActionEnd(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024LFC()
	{
		if (m_owner._0024KbC() is BattleTeamPlayer battleTeamPlayer)
		{
			string text = battleTeamPlayer._0024IIA();
			IBattleActorEnv battleActorEnv = _0024El();
			DebugUtility._0024Odb("ActorBufExtraSkillListActionEnd trigger, actorId:{0}, pos:{1}, playerCtx:{2}, sessionId:{3}, randomSeed:{4}, lastResult:{5}", m_owner._0024EbC(), m_owner._0024WbC(), text, battleActorEnv._0024FZC(), battleActorEnv._0024fZC(), battleActorEnv._0024EZC());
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
