using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufExtraSkillListActionEnd : ActorBufTriggerable
{
	public ActorBufExtraSkillListActionEnd(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024FlC()
	{
		if (m_owner._0024cGC() is BattleTeamPlayer battleTeamPlayer)
		{
			string text = battleTeamPlayer._0024uIA();
			IBattleActorEnv battleActorEnv = _0024El();
			DebugUtility._0024VDb("ActorBufExtraSkillListActionEnd trigger, actorId:{0}, pos:{1}, playerCtx:{2}, sessionId:{3}, randomSeed:{4}, lastResult:{5}", m_owner._0024wgC(), m_owner._0024oGC(), text, battleActorEnv._0024Jfd(), battleActorEnv._0024jfd(), battleActorEnv._0024Ifd());
		}
		int p = Config.FuncParams.get_Item(0);
		int num = Config.FuncParams.get_Item(Config.FuncParams.Count - 1);
		ActorBufBase p2 = null;
		List<int> range;
		if (num == 1)
		{
			range = Config.FuncParams.GetRange(1, Config.FuncParams.Count - 2);
			p2 = this;
		}
		else
		{
			range = Config.FuncParams.GetRange(1, Config.FuncParams.Count - 1);
		}
		m_owner._0024sI(p, range, p2);
	}
}
