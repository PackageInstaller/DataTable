using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondAttackTargetContainsBufCategory : ActorBufActiveCondWithActionCtx
{
	private readonly int _0024sg;

	private readonly int _0024Sg;

	private readonly bool _0024tg;

	private readonly bool _0024Tg;

	public ActorBufActiveCondAttackTargetContainsBufCategory(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024sg = _1.CondParam1;
		_0024Sg = _1.CondParam2;
		_0024tg = _1.CondParam3 == 1;
		_0024Tg = _1.CondParam4 > 0;
	}

	public override bool _0024iFC(ActorBufBase _1)
	{
		if (!base._0024iFC(_1))
		{
			return false;
		}
		BattleActorChar battleActorChar = _1._0024al();
		ActorSkillBase actorSkillBase = ((battleActorChar._0024kBC() || battleActorChar._0024LBC()) ? battleActorChar._0024lBC() : null);
		if (actorSkillBase == null)
		{
			actorSkillBase = _1._0024el();
		}
		if (actorSkillBase == null)
		{
			return false;
		}
		BattleActorBase battleActorBase = actorSkillBase._0024aCA();
		BattleActorBase battleActorBase2;
		if (battleActorBase == null)
		{
			if (battleActorChar != actorSkillBase._0024boC())
			{
				battleActorBase2 = actorSkillBase._0024boC();
			}
			else
			{
				List<BattleActorBase> list = actorSkillBase._0024ZeA();
				if (list.Count == 0)
				{
					return false;
				}
				battleActorBase2 = list.get_Item(0);
			}
		}
		else if (battleActorChar == actorSkillBase._0024boC())
		{
			battleActorBase2 = battleActorBase;
		}
		else
		{
			if (battleActorChar != battleActorBase)
			{
				return false;
			}
			battleActorBase2 = actorSkillBase._0024boC();
		}
		return battleActorBase2?._0024HcC(_0024sg, _0024Sg, _0024tg, _0024Tg) ?? false;
	}
}
