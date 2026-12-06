using Framework.Helper;
using GameLogic.UI;
using HttpProto;

namespace GameLogic.GameModules.PlayerModule;

public class TutoCondition_rogueTeamDie : TutoCondition
{
	public override void Dispose()
	{
	}

	public override void Init(string in_conditionStr)
	{
	}

	public override bool IsConditionFit()
	{
		if (MonoSingleton<UIMgr>.Valid())
		{
			ProtoData_Rogue_challengeStart__base challengeBase = Singleton<RogueManager>.Get().GetChallengeBase();
			if (challengeBase != null && challengeBase.hpList != null && challengeBase.team != null)
			{
				for (int i = 0; i < challengeBase.hpList.Length && i < challengeBase.team.Length; i++)
				{
					if (challengeBase.team[i] > 0 && challengeBase.hpList[i] == 0)
					{
						return true;
					}
				}
			}
		}
		return false;
	}
}
