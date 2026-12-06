using System.Collections.Generic;
using Framework.Helper;
using GameLogic.Helper;

namespace GameLogic.GameModules.PlayerModule;

public class TutoCondition_playerLevel : TutoCondition
{
	private int _cond;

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
				_cond = listOfProgressType_IntInt.get_Item(0).x;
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
		return Singleton<PlayerManager>.Get().Master.Level >= _cond;
	}
}
