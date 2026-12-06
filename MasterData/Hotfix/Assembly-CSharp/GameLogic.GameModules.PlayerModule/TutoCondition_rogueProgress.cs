using System.Collections.Generic;
using Framework.Helper;
using GameLogic.Helper;

namespace GameLogic.GameModules.PlayerModule;

public class TutoCondition_rogueProgress : TutoCondition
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
		return Singleton<RogueManager>.Get().CheckRogueDiffClear(_cond.x, _cond.y);
	}
}
