using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class CFSMBlackBoard : ICFSMBlackboard
{
	public BaseConditionFunc CreateCommonConditionFunc(string name)
	{
		BaseConditionFunc result = null;
		if (name == "triggered")
		{
			result = ClassPool.Get<CFSMCondtriggered>();
		}
		return result;
	}

	public BaseConditionFunc CreateConditionFunc(string fsmName, string name)
	{
		BaseConditionFunc result = null;
		if (fsmName == "Level/Logic/Monster")
		{
			switch (name)
			{
			case "AlertValue":
				result = ClassPool.Get<CFSMCond_Level_Logic_Monster_AlertValue>();
				break;
			case "IsCloseToHero":
				result = ClassPool.Get<CFSMCond_Level_Logic_Monster_IsCloseToHero>();
				break;
			case "IsHeroInPhysicalArea":
				result = ClassPool.Get<CFSMCond_Level_Logic_Monster_IsHeroInPhysicalArea>();
				break;
			case "IsHeroInSight":
				result = ClassPool.Get<CFSMCond_Level_Logic_Monster_IsHeroInSight>();
				break;
			case "IsReturningToPost":
				result = ClassPool.Get<CFSMCond_Level_Logic_Monster_IsReturningToPost>();
				break;
			case "IsTargetBeTaken":
				result = ClassPool.Get<CFSMCond_Level_Logic_Monster_IsTargetBeTaken>();
				break;
			case "SqrDisToChaseStart":
				result = ClassPool.Get<CFSMCond_Level_Logic_Monster_SqrDisToChaseStart>();
				break;
			}
		}
		return result;
	}

	public BaseCFSMState CreateState(string fsmName, string name)
	{
		BaseCFSMState result = null;
		if (fsmName == "Level/Logic/Monster")
		{
			switch (name)
			{
			case "Alert":
				result = ClassPool.Get<CFSMState_Level_Logic_Monster_Alert>();
				break;
			case "Attack":
				result = ClassPool.Get<CFSMState_Level_Logic_Monster_Attack>();
				break;
			case "Born":
				result = ClassPool.Get<CFSMState_Level_Logic_Monster_Born>();
				break;
			case "Chase":
				result = ClassPool.Get<CFSMState_Level_Logic_Monster_Chase>();
				break;
			case "Patrol":
				result = ClassPool.Get<CFSMState_Level_Logic_Monster_Patrol>();
				break;
			case "ReturnToPost":
				result = ClassPool.Get<CFSMState_Level_Logic_Monster_ReturnToPost>();
				break;
			}
		}
		return result;
	}
}
