using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;
using Lens.Gameplay.UI.Util;

namespace Lens.Gameplay.UI;

public class GameEventData_Scenario : GameEventData
{
	public override bool GetRedState()
	{
		if (!IsUnlock())
		{
			return false;
		}
		if (!NeedPreTaskReddot())
		{
			return NeedTrueEndingReddot();
		}
		return true;
	}

	public string GetViewedLocalKey()
	{
		return $"ScenarioPreTask_Viewed_{ID}";
	}

	public bool HasViewedPreTask()
	{
		return GameUtil.GetLocalIntVal(GetViewedLocalKey()) == 1;
	}

	public bool HasViewedTrueEnding()
	{
		return GameUtil.GetLocalBoolValue(Const.GetRegisterKey_TrueEndingViewed(ID));
	}

	public bool NeedTrueEndingReddot()
	{
		if (HasViewedTrueEnding())
		{
			return false;
		}
		return AzurWorld.scenarioManager.DataHelper.IsTrueEndingTimeUnlocked(ID);
	}

	public void ClearScenarioPreTaskReddot()
	{
		GameUtil.SetLocalValue(GetViewedLocalKey(), 1);
		LuaShitManager.L_ReddotManager.DoAction("clearNew", "GameAct_New_%s", ID);
		LuaShitManager.L_ReddotManager.DoAction("setDirty", "GameAct_EventsInCenter_%d", t2: true);
		LuaShitManager.L_ReddotManager.DoAction("setDirty", "GameAct_New_Single_%s", t2: true);
		LuaShitManager.L_ReddotManager.DoAction("setDirty", "GameAct_Scenario_PreTask_%s", t2: true);
		LuaShitManager.L_ReddotManager.DoAction("setDirty", "GameAct_New_%s", t2: true);
		AzurWorld.RedDotMgr.MarkDirty($"GameAct_Events_{ID}");
	}

	public bool NeedPreTaskReddot()
	{
		if (!HasViewedPreTask())
		{
			return true;
		}
		if (AzurWorld.RedDotMgr.GetRedDotState($"ScenarioQuestReward_{ID}"))
		{
			return true;
		}
		if (AzurWorld.RedDotMgr.GetRedDotState($"ScenarioSoulReward_{ID}"))
		{
			return true;
		}
		return false;
	}
}
