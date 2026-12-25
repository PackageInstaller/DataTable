using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondAttackTargetContainsBufCategory : ActorBufActiveCondWithActionCtx
{
	private readonly int _0024sg;

	private readonly int _0024Sg;

	private readonly bool _0024tg;

	private readonly bool _0024Tg;

	public ActorBufActiveCondAttackTargetContainsBufCategory(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024sg = p1.CondParam1;
		_0024Sg = p1.CondParam2;
		_0024tg = p1.CondParam3 == 1;
		_0024Tg = p1.CondParam4 > 0;
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		if (!base._0024clC(p1))
		{
			return false;
		}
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
		return battleActorBase2?._0024zhC(_0024sg, _0024Sg, _0024tg, _0024Tg) ?? false;
	}
}
