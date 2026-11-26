using System.Collections.Generic;
using Lens.Gameplay.Managers;
using Protocal.Cs;
using XLua;

namespace Lens.Gameplay.UI;

public class GameEventData_KiboSurvey : GameEventData
{
	private KiboSurvey tourGroup;

	private List<ActivityReward> rewards = new List<ActivityReward>();

	public override void InitEvent(int id, ActivityType eType)
	{
		base.InitEvent(id, eType);
	}

	public override void Populate(ActivityConf data)
	{
		base.Populate(data);
	}

	public override void PopulateEventData(Activity protoData)
	{
		base.PopulateEventData(protoData);
		rewards = protoData.rewards;
	}

	public override void OnReset()
	{
		base.OnReset();
	}

	public override bool GetRedState()
	{
		if (!IsConditionComplete())
		{
			return false;
		}
		if (!HasAnyReward())
		{
			return HasNewDay();
		}
		return true;
	}

	private bool HasNewDay()
	{
		LuaTable luaTable = LuaShitManager.L_GameEventStore.DoFunc<int, LuaTable>("getGameEventData", ID);
		if (luaTable == null)
		{
			return false;
		}
		LuaTable luaTable2 = luaTable.Get<LuaFunction>("getGameEvent")?.Func<LuaTable, LuaTable>(luaTable);
		if (luaTable2 == null)
		{
			return false;
		}
		return luaTable2.Get<LuaFunction>("HasNewDay")?.Func<LuaTable, bool>(luaTable2) ?? false;
	}

	private bool HasAnyReward()
	{
		foreach (ActivityReward reward in rewards)
		{
			if (reward.state == ActivityRewardState.ArsFinish)
			{
				return true;
			}
		}
		return false;
	}
}
