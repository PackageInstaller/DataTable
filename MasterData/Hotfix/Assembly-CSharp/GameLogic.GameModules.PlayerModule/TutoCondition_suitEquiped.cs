using Framework.Helper;
using GameLogic.UI;

namespace GameLogic.GameModules.PlayerModule;

public class TutoCondition_suitEquiped : TutoCondition
{
	public override void Dispose()
	{
	}

	public override void Init(string in_conditionStr)
	{
	}

	public override bool IsConditionFit()
	{
		if (!MonoSingleton<UIMgr>.Valid())
		{
			return false;
		}
		UI_GrowUp uI = MonoSingleton<UIMgr>.Get().GetUI<UI_GrowUp>(Name_UI.UI_GrowUp);
		if (uI == null)
		{
			return false;
		}
		return uI.IsWear;
	}
}
