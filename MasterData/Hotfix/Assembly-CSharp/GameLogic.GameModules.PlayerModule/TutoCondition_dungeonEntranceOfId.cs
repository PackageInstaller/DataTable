using System.Collections.Generic;
using Framework.Helper;
using GameLogic.Helper;
using GameLogic.UI;

namespace GameLogic.GameModules.PlayerModule;

public class TutoCondition_dungeonEntranceOfId : TutoCondition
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
		if (MonoSingleton<UIMgr>.Valid() && MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UI_DungeonEntrancePop))
		{
			UI_DungeonEntrancePop uI = MonoSingleton<UIMgr>.Get().GetUI<UI_DungeonEntrancePop>(Name_UI.UI_DungeonEntrancePop);
			if (uI != null)
			{
				return uI.DungeonId == _cond;
			}
		}
		return false;
	}
}
