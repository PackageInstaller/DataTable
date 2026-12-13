using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondAttackTargetStandOnSPLandSet : ActorBufActiveCondStandOnSPLandformBase
{
	private readonly GroundBufCategory _0024qh;

	public ActorBufActiveCondAttackTargetStandOnSPLandSet(ConfigDataActorBufActiveCondInfo _1)
		: base(_1, _1: false)
	{
		_0024qh = (GroundBufCategory)_1.CondParam2;
	}

	protected override bool _0024kFC(BattleActorGroundBuf _1)
	{
		return _1.Config.Categories.Contains(_0024qh);
	}

	protected override BattleActorBase _0024KFC(ActorBufBase _1)
	{
		BattleActorChar battleActorChar = _1._0024al();
		if (battleActorChar._0024OBC().CurStage == BattleActionStage.None)
		{
			return null;
		}
		ActorSkillBase actorSkillBase = ((battleActorChar._0024kBC() || battleActorChar._0024LBC()) ? battleActorChar._0024lBC() : null);
		if (actorSkillBase == null)
		{
			actorSkillBase = _1._0024el();
		}
		if (actorSkillBase == null)
		{
			return null;
		}
		BattleActorBase battleActorBase = actorSkillBase._0024aCA();
		if (battleActorBase == null)
		{
			if (battleActorChar != actorSkillBase._0024boC())
			{
				return actorSkillBase._0024boC();
			}
			List<BattleActorBase> list = actorSkillBase._0024ZeA();
			if (list.Count != 0)
			{
				return list.get_Item(0);
			}
			return null;
		}
		if (battleActorChar == actorSkillBase._0024boC())
		{
			return battleActorBase;
		}
		if (battleActorChar == battleActorBase)
		{
			return actorSkillBase._0024boC();
		}
		return null;
	}
}
