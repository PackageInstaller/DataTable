using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondSkillId : ActorBufActiveCondWithActionCtx
{
	private List<int> _0024Hh = new List<int>();

	public ActorBufActiveCondSkillId(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024Hh.Add(_1.CondParam1);
		_0024Hh.Add(_1.CondParam2);
		_0024Hh.Add(_1.CondParam3);
		_0024Hh.Add(_1.CondParam4);
		_0024Hh.Add(_1.CondParam5);
	}

	public override bool _0024iFC(ActorBufBase _1)
	{
		if (!base._0024iFC(_1))
		{
			return false;
		}
		ActorSkillBase activeSkill = _0024tj().ActiveSkill;
		if (activeSkill == null)
		{
			return false;
		}
		foreach (int item in _0024Hh)
		{
			if (item != 0 && item == activeSkill._0024AoC())
			{
				return true;
			}
		}
		return false;
	}
}
