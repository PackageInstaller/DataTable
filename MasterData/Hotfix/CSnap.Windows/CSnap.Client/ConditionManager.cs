#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using CSnap.Gameplay;
using Main.Client;
using Model;
using ProtoObject;
using cfg.common;

namespace CSnap.Client;

public class ConditionManager : CSnap.Core.MonoSingleton<ConditionManager>
{
	private delegate bool ConditionCheck(int[] targetParam);

	private List<RoleSort> roleList4Show;

	private readonly Dictionary<string, ConditionCheck> conditionChecks;

	private bool CheckUserLevel(int targetLevel)
	{
		ModelPlayer model = ModelFacade4All.GetModel<ModelPlayer>();
		if (model == null)
		{
			return false;
		}
		return model.UserData.Level >= targetLevel;
	}

	private bool CheckUseItemCount(int itemId, int itemCount)
	{
		ModelItem model = ModelFacade4All.GetModel<ModelItem>();
		if (model == null)
		{
			return false;
		}
		return model.GetItemCount(itemId) >= itemCount;
	}

	private bool CheckPlayerTeamFormationUp(int[] targetParam)
	{
		ModelTroop model = ModelFacade4All.GetModel<ModelTroop>();
		if (model == null || targetParam.Length == 0)
		{
			CSnapLogInstance.Error("[Condition] PlayerTeamFormationUp 条件有误, 参数不足");
			return false;
		}
		TroopMemberInfo[] aryTroopInfo = model.GetCurTroop().aryTroopInfo;
		if (aryTroopInfo == null || aryTroopInfo.Length < targetParam[0])
		{
			return false;
		}
		bool num = targetParam.Length == 1 || targetParam[1] > 0;
		bool flag = aryTroopInfo[targetParam[0] - 1].id != 0;
		if (!num)
		{
			return !flag;
		}
		return flag;
	}

	private bool CheckIsRoleInTroop(int[] targetParam)
	{
		ModelTroop model = ModelFacade4All.GetModel<ModelTroop>();
		if (model == null || targetParam.Length == 0)
		{
			CSnapLogInstance.Error("[Condition] PlayerTeamFormationUp 条件有误, 参数不足");
			return false;
		}
		return model.GetCurTroop().aryTroopInfo[0].id == targetParam[0];
	}

	private bool CheckPlayerIsInBattleTeam(int[] targetParam)
	{
		bool flag = ModelFacade4Lobby.GetModel<ModelRoom>()?.IsInBattleTeam() ?? false;
		return (targetParam.Length != 0 && targetParam[0] > 0) == flag;
	}

	private bool CheckSevenTaskStatus(int targetTaskId, int targetType)
	{
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 6)
		{
			CSnapLogInstance.Error("局内查询到了局外系统。");
			return false;
		}
		ModelTask model = ModelFacade4Lobby.GetModel<ModelTask>();
		if (model == null)
		{
			return false;
		}
		if (model.TryGetTaskInfo(targetTaskId, out var taskinfo))
		{
			return taskinfo.state == (ACTIVITY_TASK_STATE)targetType;
		}
		return targetType == 0;
	}

	private bool CheckHaveRole(int[] roleStatus)
	{
		if (roleStatus.Length == 0)
		{
			return false;
		}
		ModelRole model = ModelFacade4All.GetModel<ModelRole>();
		if (model == null)
		{
			return false;
		}
		int id = roleStatus[0];
		bool num = roleStatus.Length <= 1 || roleStatus[1] == 1;
		bool flag = model.TryGetRole(id, out var role) && role.IsOwned();
		return num == flag;
	}

	private bool CheckUserItemCount(int itemId, int count, int sign)
	{
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 6)
		{
			CSnapLogInstance.Error("局内查询到了局外系统。");
			return false;
		}
		ModelItem model = ModelFacade4All.GetModel<ModelItem>();
		if (model == null)
		{
			return false;
		}
		if (sign == 0)
		{
			return model.GetItemCount(itemId) >= count;
		}
		return model.GetItemCount(itemId) < count;
	}

	private bool CheckRoleGrade(int[] param)
	{
		if (param.Length < 2)
		{
			return false;
		}
		int id = param[0];
		int num = param[1];
		ModelRole model = ModelFacade4All.GetModel<ModelRole>();
		if (model == null)
		{
			return false;
		}
		RoleInfo role;
		return (model.TryGetRole(id, out role) ? role.grade : 0) >= num;
	}

	private bool CheckAnyRoleGrade(int[] param)
	{
		if (param.Length < 1)
		{
			return false;
		}
		int grade = param[0];
		return ModelFacade4All.GetModel<ModelRole>()?.CheckAnyRoleGrade(grade) ?? false;
	}

	private bool CheckUnlockRoleCount(int[] param)
	{
		if (param.Length < 1)
		{
			return false;
		}
		int num = param[0];
		ModelRole model = ModelFacade4All.GetModel<ModelRole>();
		if (model == null)
		{
			return false;
		}
		return model.GetOwnedRoleCount() >= num;
	}

	public ConditionManager()
	{
		conditionChecks = new Dictionary<string, ConditionCheck>
		{
			{
				"UserLevel",
				(int[] param) => CheckUserLevel(param[0])
			},
			{
				"UseItemCount",
				(int[] param) => CheckUseItemCount(param[0], param[1])
			},
			{ "PlayerTeamFormationUp", CheckPlayerTeamFormationUp },
			{ "PlayerIsInBattleTeam", CheckPlayerIsInBattleTeam },
			{
				"SevenTaskStatus",
				(int[] param) => CheckSevenTaskStatus(param[0], param[1])
			},
			{ "CheckHaveRole", CheckHaveRole },
			{
				"CheckUserItemCount",
				(int[] param) => CheckUserItemCount(param[0], param[1], param[2])
			},
			{ "CheckIsRoleInTroop", CheckIsRoleInTroop },
			{ "RoleGrade", CheckRoleGrade },
			{ "AnyRoleProficiencyLevel", CheckAnyRoleGrade },
			{ "UnlockRoleCount", CheckUnlockRoleCount }
		};
	}

	protected override void Init()
	{
		Signals.Get<CheckConditionSignal>().AddListener(CheckConditionListBySignal);
	}

	protected override void Dispose()
	{
		Signals.Get<CheckConditionSignal>().RemoveListener(CheckConditionListBySignal);
	}

	public bool CheckCondition(int condition, bool showTips = false, params int[] targetParam)
	{
		cfg.common.Condition condition2 = PbConfigManager.GetTables().TbCondition.Get(condition);
		if (condition2 == null)
		{
			CSnapLogInstance.Error("condition not exist");
			return true;
		}
		if (!conditionChecks.TryGetValue(condition2.Enum, out var value))
		{
			CSnapLogInstance.Error("条件描述状态未开发: " + condition2.Enum + "，请来ConditionManager里自己添加分支");
			return true;
		}
		bool flag = value(targetParam);
		if (!flag & showTips)
		{
			string conditionString = GetConditionString(condition, targetParam);
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowMessageTips(conditionString);
		}
		return flag;
	}

	public void CheckConditionListBySignal(int[] condition, int[][] targetParam, Action<bool> callback)
	{
		CheckConditionList(condition, showTips: false, callback, targetParam);
	}

	public bool CheckConditionList(int[] condition, bool showTips = false, Action<bool> callback = null, params int[][] targetParam)
	{
		bool flag = condition.Select((int c, int i) => CheckCondition(c, showTips, targetParam[i])).All((bool x) => x);
		callback?.Invoke(flag);
		return flag;
	}

	public bool CheckConditionList(int[][] conditionList, bool showTips)
	{
		return conditionList.All((int[] condition) => CheckCondition(condition[0], showTips, condition.Skip(1).ToArray()));
	}

	public (bool, string) CheckConditionListWithReason(int[][] conditionList, bool showTips = false)
	{
		foreach (int[] array in conditionList)
		{
			int[] targetParam = array.Skip(1).ToArray();
			if (!CheckCondition(array[0], showTips, targetParam))
			{
				return (false, GetConditionString(array[0], targetParam));
			}
		}
		return (true, "");
	}

	public string GetConditionString(int condition, params int[] targetParam)
	{
		cfg.common.Condition condition2 = PbConfigManager.GetTables().TbCondition.Get(condition);
		if (condition2 == null)
		{
			CSnapLogInstance.Error("condition not exist");
			return "";
		}
		LocalizationManager.Instance.TryGetLanguage((ulong)condition2.Explain, out var value);
		if (targetParam.Length == 0)
		{
			return value;
		}
		switch (targetParam.Length)
		{
		case 1:
			return string.Format(value, IntToStringCache.ToStringCached(targetParam[0]));
		case 2:
			return string.Format(value, IntToStringCache.ToStringCached(targetParam[0]), IntToStringCache.ToStringCached(targetParam[1]));
		case 3:
			return string.Format(value, IntToStringCache.ToStringCached(targetParam[0]), IntToStringCache.ToStringCached(targetParam[1]), IntToStringCache.ToStringCached(targetParam[2]));
		case 4:
			return string.Format(value, IntToStringCache.ToStringCached(targetParam[0]), IntToStringCache.ToStringCached(targetParam[1]), IntToStringCache.ToStringCached(targetParam[2]), IntToStringCache.ToStringCached(targetParam[3]));
		default:
			CSnapLogInstance.Error("数量超出，请补充方法。");
			return value;
		}
	}
}
