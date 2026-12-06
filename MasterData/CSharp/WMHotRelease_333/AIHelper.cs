using System.Collections.Generic;

public static class AIHelper
{
	public const string NULL_AI = "null";

	public const AIType DefaultAI = AIType.EnemyAI_Normal;

	private static IReadOnlyDictionary<AIType, string> AINames = new Dictionary<AIType, string>
	{
		{
			AIType.None,
			"空"
		},
		{
			AIType.BaseAI,
			"己方基础AI"
		},
		{
			AIType.DecorationBaseAI,
			"装饰物AI"
		},
		{
			AIType.AttackableDecorationBaseAI,
			"带攻击属性的建筑物"
		},
		{
			AIType.SelfPropelledArtilleryAI,
			"己方自行火炮AI"
		},
		{
			AIType.AirBomberAI,
			"己方轰炸机AI"
		},
		{
			AIType.RepairVehicleAI,
			"己方维修车AI"
		},
		{
			AIType.FlakCannonAI,
			"己方特殊防空炮AI"
		},
		{
			AIType.NPCAI_Escape,
			"NPC逃逸型"
		},
		{
			AIType.NPCAI_MoveFirstAndSelectiveAttack,
			"路径撤离型"
		},
		{
			AIType.BarbetteAI,
			"炮台AI"
		},
		{
			AIType.Gun88mmAI,
			"88炮AI"
		},
		{
			AIType.Gun88mmMiniAI,
			"88炮召唤物AI"
		},
		{
			AIType.B4AI,
			"B4 AI"
		},
		{
			AIType.KV2AI,
			"KV2 AI"
		},
		{
			AIType.CanNotMoveAI,
			"玩家单位不能移动 AI"
		},
		{
			AIType.EnemyAI_AirBomber,
			"敌方轰炸机AI"
		},
		{
			AIType.EnemyAI_SPG,
			"敌方火炮AI"
		},
		{
			AIType.EnemyAI_OnlyAttackBack,
			"仅反击AI"
		},
		{
			AIType.EnemyAI_Normal,
			"自动普通型"
		},
		{
			AIType.EnmeyAI_WarningUnit,
			"敌方警戒/伏击单位"
		},
		{
			AIType.EnemyAI_Cure,
			"敌方治疗型"
		},
		{
			AIType.EnemyAI_Repair,
			"敌方维修型"
		},
		{
			AIType.EnemyAI_EscapeHadSkill,
			"【废弃】敌方逃逸型(有技能)"
		},
		{
			AIType.EnemyAI_EscapeNoSkill,
			"【废弃】敌方逃逸型(无技能)"
		},
		{
			AIType.NPCAI_MoveFirst,
			"NPC AI"
		},
		{
			AIType.NPCAI_MoveToTarget,
			"NPC MoveToTarget"
		},
		{
			AIType.EnemyAI_10058,
			"蝎蝽级"
		},
		{
			AIType.EnemyAI_10147,
			"石虎级R型"
		},
		{
			AIType.EnemyAI_20007,
			"梦魇"
		},
		{
			AIType.AdvancedWarsUnitAI,
			"高级战争AI"
		}
	};

	public static string GetAIByType(AIType aiType)
	{
		if (!AINames.TryGetValue(aiType, out var value))
		{
			return "null";
		}
		return value;
	}

	public static bool HasAttackAttency(AIType curAIType)
	{
		return true;
	}

	public static bool IsSpecialFlakCannon(BaseUnitModel model)
	{
		return model.cardId == 1023;
	}
}
