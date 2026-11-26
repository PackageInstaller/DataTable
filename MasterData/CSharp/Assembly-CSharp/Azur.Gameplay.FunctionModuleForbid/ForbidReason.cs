using System.Collections.Generic;
using Lens.Framework;

namespace Azur.Gameplay.FunctionModuleForbid;

public class ForbidReason : IClass
{
	public bool isCustomReason { get; private set; }

	public EForbidReasonType reasonType { get; private set; }

	public string customReasonType { get; private set; }

	internal HashSet<EForbidModuleType> forbidModules { get; private set; } = new HashSet<EForbidModuleType>();

	internal Dictionary<EForbidModuleType, List<ForbidAction>> forbidActionDic { get; private set; } = new Dictionary<EForbidModuleType, List<ForbidAction>>();

	public uint objIndex { get; set; }

	public int version { get; set; }

	internal void Init(bool isCustomReason, EForbidReasonType reasonType, string customReasonType)
	{
		this.isCustomReason = isCustomReason;
		if (!isCustomReason)
		{
			this.reasonType = reasonType;
			this.customReasonType = null;
		}
		else
		{
			this.customReasonType = customReasonType;
			this.reasonType = EForbidReasonType.Common;
		}
	}

	internal void AddForbidAction(EForbidModuleType moduleType, ForbidAction action)
	{
		if (action != null && moduleType != EForbidModuleType.None && !forbidModules.Contains(moduleType))
		{
			if (!forbidActionDic.TryGetValue(moduleType, out var value))
			{
				value = new List<ForbidAction>();
				forbidActionDic.Add(moduleType, value);
			}
			if (!value.Contains(action))
			{
				value.Add(action);
			}
		}
	}

	internal bool TryGetForbidAction<T>(EForbidModuleType moduleType, out T action) where T : ForbidAction
	{
		action = null;
		if (moduleType == EForbidModuleType.None)
		{
			return false;
		}
		if (!forbidActionDic.TryGetValue(moduleType, out var value))
		{
			return false;
		}
		foreach (ForbidAction item in value)
		{
			if (item is T val)
			{
				action = val;
				return true;
			}
		}
		return false;
	}

	public void OnReset()
	{
		isCustomReason = false;
		reasonType = EForbidReasonType.Common;
		customReasonType = null;
		forbidModules.Clear();
		foreach (KeyValuePair<EForbidModuleType, List<ForbidAction>> item in forbidActionDic)
		{
			foreach (ForbidAction item2 in item.Value)
			{
				ClassManager.Free(item2);
			}
			item.Value.Clear();
		}
		forbidActionDic.Clear();
	}
}
