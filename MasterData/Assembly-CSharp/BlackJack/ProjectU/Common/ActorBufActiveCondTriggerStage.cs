using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondTriggerStage : ActorBufActiveCondWithActionCtx
{
	private readonly BattleStageType _0024Yh;

	private static readonly Dictionary<BattleStageType, BattleActionStage> _0024zh = new Dictionary<BattleStageType, BattleActionStage>
	{
		{
			BattleStageType.BattleStageType_BeforeActionExec,
			BattleActionStage.PreActionExec
		},
		{
			BattleStageType.BattleStageType_AfterActionExec,
			BattleActionStage.PostActionExec
		},
		{
			BattleStageType.BattleStageType_ActionEnd,
			BattleActionStage.ActionEnd
		}
	};

	private static readonly Dictionary<BattleStageType, BattleActionStage> _0024Zh = new Dictionary<BattleStageType, BattleActionStage>
	{
		{
			BattleStageType.BattleStageType_BattleTurnStart,
			BattleActionStage.BattleTurnStart
		},
		{
			BattleStageType.BattleStageType_BattleTurnEnd,
			BattleActionStage.BattleTurnEnd
		},
		{
			BattleStageType.BattleStageType_BeforeCastSkill,
			BattleActionStage.BeforeCastSkill
		}
	};

	public ActorBufActiveCondTriggerStage(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024Yh = (BattleStageType)_1.CondParam1;
	}

	public override bool _0024iFC(ActorBufBase _1)
	{
		if (!base._0024iFC(_1))
		{
			return false;
		}
		BattleActorChar battleActorChar = _1._0024al();
		if (BattleStageType.BattleStageType_CampStart == _0024Yh)
		{
			BattleCamp battleCamp = battleActorChar._0024KbC()._0024QHA();
			if (_0024tj().CurStage == BattleActionStage.AttackCampStart)
			{
				return battleCamp == BattleCamp.Attack;
			}
			if (_0024tj().CurStage == BattleActionStage.DefendCampStart)
			{
				return battleCamp == BattleCamp.Defend;
			}
			if (_0024tj().CurStage == BattleActionStage.NeutralCampStart)
			{
				return battleCamp == BattleCamp.Neutral;
			}
		}
		else
		{
			if (_0024zh.TryGetValue(_0024Yh, out var value))
			{
				if (_0024tj().ActionInitiator == battleActorChar)
				{
					return _0024tj().CurStage == value;
				}
				return false;
			}
			if (_0024Zh.TryGetValue(_0024Yh, out value))
			{
				return _0024tj().CurStage == value;
			}
		}
		return false;
	}
}
