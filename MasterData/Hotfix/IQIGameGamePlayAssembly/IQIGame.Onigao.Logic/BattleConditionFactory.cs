using System.Collections.Generic;

namespace IQIGame.Onigao.Logic;

public static class BattleConditionFactory
{
	public static IBattleCondition Create(EBattleConditionType type, IReadOnlyList<int> param)
	{
		IBattleCondition battleCondition = null;
		switch (type)
		{
		case EBattleConditionType.KillEnemy:
			battleCondition = new BattleCondition_KillEnemy();
			break;
		case EBattleConditionType.StayAlive:
			battleCondition = new BattleCondition_StayAlive();
			break;
		case EBattleConditionType.HurtEnemy:
			battleCondition = new BattleCondition_HurtEnemy();
			break;
		case EBattleConditionType.CastSkill:
			battleCondition = new BattleCondition_CastSkill();
			break;
		case EBattleConditionType.SelfHpLowWhenTurnStart:
			battleCondition = new BattleCondition_SelfHpLowWhenTurnStart();
			break;
		case EBattleConditionType.SelfHpLow:
			battleCondition = new BattleCondition_SelfHpLow();
			break;
		case EBattleConditionType.GuideBattle:
			battleCondition = new BattleCondition_Guide();
			break;
		}
		battleCondition?.Initialize(param);
		return battleCondition;
	}
}
