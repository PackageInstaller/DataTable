using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondTargetIsSrcActor : ActorBufActiveCondWithActionCtx
{
	private readonly int _0024xh;

	private readonly bool _0024Xh;

	private readonly bool _0024avA;

	public ActorBufActiveCondTargetIsSrcActor(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024xh = p1.CondParam1;
		_0024Xh = p1.CondParam2 == 1;
		_0024avA = p1.CondParam2 == 2;
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		if (!base._0024clC(p1))
		{
			return false;
		}
		if (_0024avA)
		{
			return _0024DKB(p1);
		}
		ActorSkillBase actorSkillBase = p1._0024el();
		if (actorSkillBase == null)
		{
			return false;
		}
		bool flag = p1._0024al() == actorSkillBase._0024WtC();
		List<BattleActorBase> list = actorSkillBase._0024cEA();
		if (list.Count == 0)
		{
			return false;
		}
		if (flag && _0024Xh)
		{
			bool flag2 = p1._0024bl() != null && list.Contains(p1._0024bl());
			if (_0024xh != 1)
			{
				if (_0024xh == 0)
				{
					return !flag2;
				}
				return false;
			}
			return flag2;
		}
		BattleActorBase battleActorBase = (flag ? list.get_Item(0) : actorSkillBase._0024WtC());
		if (battleActorBase != null)
		{
			if (_0024xh == 1)
			{
				return battleActorBase == p1._0024bl();
			}
			if (_0024xh == 0)
			{
				return battleActorBase != p1._0024bl();
			}
		}
		return false;
	}

	private bool _0024DKB(ActorBufBase p1)
	{
		BattleActorChar battleActorChar = p1._0024al();
		ActorSkillBase actorSkillBase = ((battleActorChar._0024BhC() || battleActorChar._0024dhC()) ? battleActorChar._0024ChC() : null);
		if (actorSkillBase == null)
		{
			actorSkillBase = p1._0024el();
		}
		if (actorSkillBase == null)
		{
			return false;
		}
		BattleActorBase battleActorBase = actorSkillBase._0024CCA();
		BattleActorBase battleActorBase2;
		if (battleActorBase == null)
		{
			if (battleActorChar != actorSkillBase._0024WtC())
			{
				battleActorBase2 = actorSkillBase._0024WtC();
			}
			else
			{
				List<BattleActorBase> list = actorSkillBase._0024cEA();
				if (list.Count == 0)
				{
					return false;
				}
				battleActorBase2 = list.get_Item(0);
			}
		}
		else if (battleActorChar == actorSkillBase._0024WtC())
		{
			battleActorBase2 = battleActorBase;
		}
		else
		{
			if (battleActorChar != battleActorBase)
			{
				return false;
			}
			battleActorBase2 = actorSkillBase._0024WtC();
		}
		if (battleActorBase2 != null)
		{
			if (_0024xh != 1)
			{
				if (_0024xh == 0)
				{
					return battleActorBase2 != p1._0024bl();
				}
				return false;
			}
			return battleActorBase2 == p1._0024bl();
		}
		return false;
	}
}
