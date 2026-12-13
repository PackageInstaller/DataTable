using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillCooperateAttackHit : ActorSkillCooperateAttackBase
{
	public ActorSkillCooperateAttackHit(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
	}

	protected override void _0024FSC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		_0024RDA();
		_0024uEA(_1, _1, _1);
		_0024UEA(_1, _1, _1);
	}
}
