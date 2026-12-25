using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillCooperateAttackHit : ActorSkillCooperateAttackBase
{
	public ActorSkillCooperateAttackHit(ConfigDataSkillInfo p1, ISkillEnv p2)
		: base(p1, p2)
	{
	}

	protected override void _0024eTC(BattleGrid p1, bool p2 = false, List<int> p3 = null)
	{
		_0024wDA();
		_0024zEA(p1, p2, p3);
		_0024ZEA(p1, p2, p3);
	}
}
