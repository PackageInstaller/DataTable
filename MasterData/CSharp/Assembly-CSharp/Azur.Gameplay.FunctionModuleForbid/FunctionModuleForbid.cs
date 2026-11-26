using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.FunctionModuleForbid;

public class FunctionModuleForbid : IClass
{
	public HashSet<EForbidReasonType> forbidReasons = new HashSet<EForbidReasonType>();

	public HashSet<string> customForbidReasons = new HashSet<string>();

	internal Dictionary<Type, List<ForbidAction>> forbidActionDic { get; private set; } = new Dictionary<Type, List<ForbidAction>>();

	public EForbidModuleType forbidModuleType { get; private set; }

	public bool isForbid
	{
		get
		{
			if (forbidReasons.Count <= 0)
			{
				return customForbidReasons.Count > 0;
			}
			return true;
		}
	}

	public uint objIndex { get; set; }

	public int version { get; set; }

	internal void Forbid(ForbidReason reason)
	{
		bool flag = !isForbid;
		if (reason.isCustomReason)
		{
			if (!customForbidReasons.Add(reason.customReasonType))
			{
				return;
			}
		}
		else if (!forbidReasons.Add(reason.reasonType))
		{
			return;
		}
		if (reason.forbidActionDic.TryGetValue(forbidModuleType, out var value))
		{
			foreach (ForbidAction item in value)
			{
				bool flag2 = true;
				Type type = item.GetType();
				if (forbidActionDic.TryGetValue(type, out var value2))
				{
					if (!item.allowMultiple && value2.Count > 0)
					{
						continue;
					}
					foreach (ForbidAction item2 in value2)
					{
						if (!item2.allowMultiple)
						{
							flag2 = false;
							break;
						}
					}
				}
				else
				{
					value2 = new List<ForbidAction>();
					forbidActionDic.Add(type, value2);
				}
				if (flag2)
				{
					value2.Add(item);
				}
			}
		}
		foreach (List<ForbidAction> value3 in forbidActionDic.Values)
		{
			foreach (ForbidAction item3 in value3)
			{
				item3.OnForbidReasonAdd(reason.isCustomReason, reason.reasonType, reason.customReasonType);
				if (flag)
				{
					item3.OnForbid();
				}
			}
		}
		VarList varList = VarList.Get() < forbidModuleType;
		varList = varList < reason.isCustomReason;
		varList = ((!reason.isCustomReason) ? (varList < reason.reasonType) : (varList < reason.customReasonType));
		AzurWorld.FunctionModuleForbidMgr.Dispatch(EFunctionModuleForbidEvent.ForbidReasonAdd, varList);
		if (flag)
		{
			AzurWorld.FunctionModuleForbidMgr.Dispatch(EFunctionModuleForbidEvent.Forbid, VarList.Get() < forbidModuleType);
		}
	}

	internal void EndForbid(ForbidReason reason)
	{
		bool flag = customForbidReasons.Count + forbidReasons.Count <= 1;
		if (reason.isCustomReason)
		{
			if (!customForbidReasons.Contains(reason.customReasonType))
			{
				return;
			}
		}
		else if (!forbidReasons.Contains(reason.reasonType))
		{
			return;
		}
		foreach (List<ForbidAction> value3 in forbidActionDic.Values)
		{
			foreach (ForbidAction item in value3)
			{
				item.OnForbidReasonRemove(reason.isCustomReason, reason.reasonType, reason.customReasonType);
				if (flag)
				{
					item.OnForbidEnd();
				}
			}
		}
		VarList varList = VarList.Get() < forbidModuleType;
		varList = varList < reason.isCustomReason;
		varList = ((!reason.isCustomReason) ? (varList < reason.reasonType) : (varList < reason.customReasonType));
		AzurWorld.FunctionModuleForbidMgr.Dispatch(EFunctionModuleForbidEvent.ForbidReasonRemove, varList);
		if (flag)
		{
			AzurWorld.FunctionModuleForbidMgr.Dispatch(EFunctionModuleForbidEvent.ForbidEnd, VarList.Get() < forbidModuleType);
		}
		if (reason.forbidActionDic.TryGetValue(forbidModuleType, out var value))
		{
			foreach (ForbidAction item2 in value)
			{
				Type type = item2.GetType();
				if (forbidActionDic.TryGetValue(type, out var value2))
				{
					value2.Remove(item2);
				}
			}
		}
		if (reason.isCustomReason)
		{
			customForbidReasons.Remove(reason.customReasonType);
		}
		else
		{
			forbidReasons.Remove(reason.reasonType);
		}
	}

	internal void OnRefuseReq()
	{
		foreach (List<ForbidAction> value in forbidActionDic.Values)
		{
			foreach (ForbidAction item in value)
			{
				item.OnReqRefuseWhenForbid();
			}
		}
	}

	internal void Init(EForbidModuleType moduleType)
	{
		forbidModuleType = moduleType;
	}

	public void OnReset()
	{
		forbidModuleType = EForbidModuleType.None;
		forbidReasons.Clear();
		customForbidReasons.Clear();
		foreach (List<ForbidAction> value in forbidActionDic.Values)
		{
			value.Clear();
		}
		forbidActionDic.Clear();
	}
}
