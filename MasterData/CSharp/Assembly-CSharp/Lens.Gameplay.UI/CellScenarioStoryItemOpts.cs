using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class CellScenarioStoryItemOpts : UIModuleOptions
{
	public int startingId;

	public bool isComplted;

	public EModuleScenarioStoryUnLockType unLockType;

	public double unLockTime;

	public string unLockDesc;

	private static ActivityConf TimeInfo => AzurWorld.scenarioManager.RuntimeData.TimeInfo;

	public static CellScenarioStoryItemOpts SetData(TDGameEventsCulStarting config)
	{
		if (config == null)
		{
			return null;
		}
		List<int> conditions = GetConditions(config);
		int unlockTimeOffset = config.unlockTime * 24 * 3600;
		EModuleScenarioStoryUnLockType eModuleScenarioStoryUnLockType = GetUnLockType(conditions, unlockTimeOffset);
		if (eModuleScenarioStoryUnLockType == EModuleScenarioStoryUnLockType.End)
		{
			return null;
		}
		CellScenarioStoryItemOpts data = GetData();
		data.startingId = config.startingId;
		data.isComplted = AzurWorld.scenarioManager.GlobalData.IsStartingComplete(AzurWorld.scenarioManager.GlobalData.CurSelectionID, config.startingId);
		data.SetUnLockData(eModuleScenarioStoryUnLockType, conditions, unlockTimeOffset);
		return data;
	}

	private static CellScenarioStoryItemOpts GetData()
	{
		CellScenarioStoryItemOpts cellScenarioStoryItemOpts = ClassManager.Get<CellScenarioStoryItemOpts>();
		cellScenarioStoryItemOpts.OnReset();
		return cellScenarioStoryItemOpts;
	}

	public void Clear()
	{
		ClassManager.Free(this);
	}

	private static List<int> GetConditions(TDGameEventsCulStarting config)
	{
		List<int> resultList = new List<int>();
		config.condition.ToListInt(ref resultList);
		return resultList;
	}

	private static string GetConditionDes(List<int> conditions)
	{
		return string.Empty;
	}

	private void SetUnLockData(EModuleScenarioStoryUnLockType unLockType, List<int> conditions, int unlockTimeOffset)
	{
		this.unLockType = unLockType;
		switch (unLockType)
		{
		case EModuleScenarioStoryUnLockType.Condition:
			unLockDesc = GetConditionDes(conditions);
			break;
		case EModuleScenarioStoryUnLockType.TimeCD:
			unLockTime = ((TimeInfo == null) ? 0 : (TimeInfo.startTime + unlockTimeOffset));
			break;
		}
	}

	private static EModuleScenarioStoryUnLockType GetUnLockType(List<int> conditions, int unlockTimeOffset)
	{
		if (TimeInfo == null)
		{
			return EModuleScenarioStoryUnLockType.Opened;
		}
		bool flag = conditions.Count == 0 || AzurWorld.ConditionMgr.CheckCond(conditions);
		long num = TimeInfo.startTime + unlockTimeOffset;
		if ((double)TimeInfo.endTime > TimeUtility.NowServer)
		{
			if ((double)num < TimeUtility.NowServer)
			{
				if (flag)
				{
					return EModuleScenarioStoryUnLockType.Opened;
				}
				return EModuleScenarioStoryUnLockType.Condition;
			}
			if (flag)
			{
				return EModuleScenarioStoryUnLockType.TimeCD;
			}
			return EModuleScenarioStoryUnLockType.Condition;
		}
		return EModuleScenarioStoryUnLockType.End;
	}

	public string GetUnLockStr()
	{
		switch (unLockType)
		{
		case EModuleScenarioStoryUnLockType.Condition:
			return TDWordsTable.Get("ui_event_cult_unlock_tips");
		case EModuleScenarioStoryUnLockType.TimeCD:
		{
			string arg = TimeUtility.LeftCountdownShow(unLockTime);
			return TDWordsTable.Get("ui_event_cult_unlock_tips_time", arg);
		}
		default:
			return string.Empty;
		}
	}
}
