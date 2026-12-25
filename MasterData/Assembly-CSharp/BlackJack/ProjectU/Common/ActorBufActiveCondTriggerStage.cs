using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondTriggerStage : ActorBufActiveCondWithActionCtx
{
	private readonly BattleStageType _0024zh;

	private static readonly Dictionary<BattleStageType, BattleActionStage> _0024Zh = new Dictionary<BattleStageType, BattleActionStage>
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

	private static readonly Dictionary<BattleStageType, BattleActionStage> _0024aH = new Dictionary<BattleStageType, BattleActionStage>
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

	public ActorBufActiveCondTriggerStage(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024zh = (BattleStageType)p1.CondParam1;
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		if (!base._0024clC(p1))
		{
			return false;
		}
		BattleActorChar battleActorChar = p1._0024al();
		if (BattleStageType.BattleStageType_CampStart == _0024zh)
		{
			BattleCamp battleCamp = battleActorChar._0024cGC()._0024ciA();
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
			if (_0024Zh.TryGetValue(_0024zh, out var value))
			{
				if (_0024tj().ActionInitiator == battleActorChar)
				{
					return _0024tj().CurStage == value;
				}
				return false;
			}
			if (_0024aH.TryGetValue(_0024zh, out value))
			{
				return _0024tj().CurStage == value;
			}
		}
		return false;
	}
}
