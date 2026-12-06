using System.Collections.Generic;
using Framework.Helper;
using GameLogic.Helper;
using GameLogic.UI;

namespace GameLogic.GameModules.PlayerModule;

public class TutoCondition_mainScenePage : TutoCondition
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
		if (MonoSingleton<UIMgr>.Valid() && MonoSingleton<UIMgr>.Get().IsInCityNoOtherOpenUI())
		{
			UI_Main uI = MonoSingleton<UIMgr>.Get().GetUI<UI_Main>(Name_UI.UI_Main);
			if (uI != null)
			{
				return uI.Page == (UI_Main.PageLabel)_cond;
			}
		}
		return false;
	}
}
