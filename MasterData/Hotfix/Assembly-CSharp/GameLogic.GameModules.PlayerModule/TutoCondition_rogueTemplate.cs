using System.Collections.Generic;
using Framework.Helper;
using GameLogic.Helper;
using HttpProto;

namespace GameLogic.GameModules.PlayerModule;

public class TutoCondition_rogueTemplate : TutoCondition
{
	private VecInt2 _cond;

	public override void Dispose()
	{
	}

	public override void Init(string in_conditionStr)
	{
		if (!in_conditionStr.IsNullOrEmpty())
		{
			List<VecInt2> listOfProgressType_IntInt = getListOfProgressType_IntInt(in_conditionStr, _type);
			if (listOfProgressType_IntInt.Count > 0)
			{
				_cond = listOfProgressType_IntInt.get_Item(0);
			}
		}
	}

	public override bool IsConditionFit()
	{
		if (!Singleton<PlayerManager>.Valid())
		{
			return false;
		}
		if (Singleton<PlayerManager>.Get().Master == null)
		{
			return false;
		}
		int x = _cond.x;
		ProtoData_Rogue_challengeStart__base challengeBase = Singleton<RogueManager>.Get().GetChallengeBase();
		if (challengeBase != null)
		{
			return DataMisc.GetRogueTemplate(challengeBase.area, challengeBase.difficulty, challengeBase.floor) == x;
		}
		return false;
	}
}
