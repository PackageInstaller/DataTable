using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondAttackTargetStandOnSPLandSet : ActorBufActiveCondStandOnSPLandformBase
{
	private readonly GroundBufCategory _0024qh;

	public ActorBufActiveCondAttackTargetStandOnSPLandSet(ConfigDataActorBufActiveCondInfo p1)
		: base(p1, p2: false)
	{
		_0024qh = (GroundBufCategory)p1.CondParam2;
	}

	protected override bool _0024elC(BattleActorGroundBuf p1)
	{
		return p1.Config.Categories.Contains(_0024qh);
	}

	protected override BattleActorBase _0024ElC(ActorBufBase p1)
	{
		BattleActorChar battleActorChar = p1._0024al();
		if (battleActorChar._0024ghC().CurStage == BattleActionStage.None)
		{
			return null;
		}
		ActorSkillBase actorSkillBase = ((battleActorChar._0024BhC() || battleActorChar._0024dhC()) ? battleActorChar._0024ChC() : null);
		if (actorSkillBase == null)
		{
			actorSkillBase = p1._0024el();
		}
		if (actorSkillBase == null)
		{
			return null;
		}
		BattleActorBase battleActorBase = actorSkillBase._0024CCA();
		if (battleActorBase == null)
		{
			if (battleActorChar != actorSkillBase._0024WtC())
			{
				return actorSkillBase._0024WtC();
			}
			List<BattleActorBase> list = actorSkillBase._0024cEA();
			if (list.Count != 0)
			{
				return list.get_Item(0);
			}
			return null;
		}
		if (battleActorChar == actorSkillBase._0024WtC())
		{
			return battleActorBase;
		}
		if (battleActorChar == battleActorBase)
		{
			return actorSkillBase._0024WtC();
		}
		return null;
	}
}
