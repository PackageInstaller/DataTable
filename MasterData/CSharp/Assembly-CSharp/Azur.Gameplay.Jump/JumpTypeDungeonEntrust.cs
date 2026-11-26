using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.StatisticPoint;
using Azur.Gameplay.Table;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using XLua;

namespace Azur.Gameplay.Jump;

public class JumpTypeDungeonEntrust : JumpTypeBase
{
	public override DataConst.CommonJumpType jumpType => DataConst.CommonJumpType.DungeonEntrust;

	public override bool Jump(TDCommonJump jumpCfg, JumpParamBase extraParam, bool ignoreProxyType)
	{
		if (!AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(173))
		{
			return false;
		}
		List<string> param = jumpCfg.param;
		if (param != null && param.Count > 2)
		{
			int.TryParse(param.get_Item(2), out var result);
			if (!IsEntrustUnlocked(result, out var reason))
			{
				AzurWorld.FlymsgManager.ShowNormalMsg(reason);
				return false;
			}
		}
		if (!string.IsNullOrEmpty(jumpCfg.page))
		{
			AzurWorld.StatisticPointMgr.Dispatch(EStatisticPointEvent.EMainPage2, VarList.Get() < jumpCfg.page < 6 < string.Empty < string.Empty);
		}
		return true;
	}

	public override bool CheckCanJump(JumpManager jumpManager, TDCommonJump jumpData)
	{
		bool flag = AzurWorld.IntegrateMgr.SystemUnlockModule.Check(173);
		List<string> param = jumpData.param;
		if (flag && param != null && param.Count > 0)
		{
			int result = 0;
			if (param.Count < 3)
			{
				int.TryParse(param.get_Item(0), out result);
			}
			else
			{
				int.TryParse(param.get_Item(2), out result);
			}
			if (result != 0)
			{
				flag = IsEntrustUnlocked(result, out var _);
			}
		}
		return flag;
	}

	public bool IsEntrustUnlocked(int id, out string reason)
	{
		List<List<int>> taskUnlock = TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetData(id).taskUnlock;
		for (int i = 0; i < taskUnlock.Count; i++)
		{
			LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			for (int j = 0; j < taskUnlock.get_Item(i).Count; j++)
			{
				luaTable.Set(j + 1, taskUnlock.get_Item(i).get_Item(j));
			}
			if (!LuaShitManager.ConditionManager.DoFunc<LuaTable, bool>("singleIsComplete", luaTable))
			{
				reason = LuaShitManager.ConditionManager.DoFunc<LuaTable, string>("getSingleDesc", luaTable);
				return false;
			}
		}
		reason = string.Empty;
		return true;
	}

	public void JumpToDungeonEntrust(List<string> jumpParam)
	{
		if (AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(173) && jumpParam != null && jumpParam.Count > 2)
		{
			int.TryParse(jumpParam.get_Item(2), out var result);
			if (!IsEntrustUnlocked(result, out var reason))
			{
				AzurWorld.FlymsgManager.ShowNormalMsg(reason);
			}
		}
	}
}
