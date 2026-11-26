using System.Collections.Generic;
using Azur.Gameplay.Core.Play;
using Lens.Framework;

namespace Azur.Gameplay.FunctionModuleForbid;

public class FunctionModuleForbidManager : BasePlay<EFunctionModuleForbidEvent>
{
	private Dictionary<EForbidModuleType, FunctionModuleForbid> m_ModuleForbidDic;

	private Dictionary<EForbidReasonType, ForbidReason> m_ForbidReasonDic;

	private Dictionary<string, ForbidReason> m_CustomForbidReasonDic;

	public ForbidReasonBuilder reasonBuilder { get; private set; }

	public bool TryGetForbidReason(bool isCustomReason, EForbidReasonType reasonType, string customReasonType, out ForbidReason reason)
	{
		reason = null;
		if (isCustomReason && !string.IsNullOrEmpty(customReasonType))
		{
			return m_CustomForbidReasonDic.TryGetValue(customReasonType, out reason);
		}
		if (!isCustomReason)
		{
			return m_ForbidReasonDic.TryGetValue(reasonType, out reason);
		}
		return false;
	}

	public bool TryRegisterForbidReason(ForbidReason reason)
	{
		if (reason == null)
		{
			return false;
		}
		if (reason.isCustomReason)
		{
			if (m_CustomForbidReasonDic.ContainsKey(reason.customReasonType))
			{
				return false;
			}
		}
		else if (m_ForbidReasonDic.ContainsKey(reason.reasonType))
		{
			return false;
		}
		foreach (EForbidModuleType key in reason.forbidActionDic.Keys)
		{
			if (!m_ModuleForbidDic.TryGetValue(key, out var value))
			{
				value = ClassManager.Get<FunctionModuleForbid>();
				value.Init(key);
				m_ModuleForbidDic.Add(key, value);
			}
		}
		if (reason.isCustomReason)
		{
			m_CustomForbidReasonDic.Add(reason.customReasonType, reason);
		}
		else
		{
			m_ForbidReasonDic.Add(reason.reasonType, reason);
		}
		foreach (EForbidModuleType forbidModule in reason.forbidModules)
		{
			if (m_ModuleForbidDic.TryGetValue(forbidModule, out var value2))
			{
				value2.Forbid(reason);
			}
		}
		return true;
	}

	public void UnRegisterForbidReason(EForbidReasonType reason)
	{
		if (m_ForbidReasonDic.TryGetValue(reason, out var value))
		{
			UnRegisterForbidReason(value);
		}
	}

	public void UnRegisterForbidReason(string customReason)
	{
		if (m_CustomForbidReasonDic.TryGetValue(customReason, out var value))
		{
			UnRegisterForbidReason(value);
		}
	}

	public void Forbid(EForbidModuleType module, EForbidReasonType reason = EForbidReasonType.Common)
	{
		if (m_ForbidReasonDic.TryGetValue(reason, out var value))
		{
			Forbid(module, value);
		}
	}

	public void EndForbid(EForbidModuleType module, EForbidReasonType reason = EForbidReasonType.Common)
	{
		if (m_ForbidReasonDic.TryGetValue(reason, out var value))
		{
			EndForbid(module, value);
		}
	}

	public void Forbid(EForbidModuleType module, string customReason)
	{
		if (m_CustomForbidReasonDic.TryGetValue(customReason, out var value))
		{
			Forbid(module, value);
		}
	}

	public void EndForbid(EForbidModuleType module, string customReason)
	{
		if (m_CustomForbidReasonDic != null && m_CustomForbidReasonDic.TryGetValue(customReason, out var value))
		{
			EndForbid(module, value);
		}
	}

	public bool CheckIsFunctionModuleForbid(EForbidModuleType module, bool isRefuseReq = false)
	{
		if (module == EForbidModuleType.None || module == EForbidModuleType.MaxValue)
		{
			return false;
		}
		if (!m_ModuleForbidDic.TryGetValue(module, out var value))
		{
			return false;
		}
		if (value.isForbid & isRefuseReq)
		{
			value.OnRefuseReq();
		}
		return value.isForbid;
	}

	protected override void OnCreate()
	{
		base.OnCreate();
		m_ModuleForbidDic = new Dictionary<EForbidModuleType, FunctionModuleForbid>();
		m_ForbidReasonDic = new Dictionary<EForbidReasonType, ForbidReason>();
		m_CustomForbidReasonDic = new Dictionary<string, ForbidReason>();
		reasonBuilder = new ForbidReasonBuilder();
		InitCommonForbidReason();
	}

	protected override void OnDispose()
	{
		base.OnDispose();
		foreach (FunctionModuleForbid value in m_ModuleForbidDic.Values)
		{
			ClassManager.Free(value);
		}
		m_ModuleForbidDic = null;
		foreach (ForbidReason value2 in m_ForbidReasonDic.Values)
		{
			ClassManager.Free(value2);
		}
		m_ForbidReasonDic = null;
		foreach (ForbidReason value3 in m_CustomForbidReasonDic.Values)
		{
			ClassManager.Free(value3);
		}
		m_CustomForbidReasonDic = null;
		reasonBuilder.AbandonBuild();
		reasonBuilder = null;
	}

	private void InitCommonForbidReason()
	{
		reasonBuilder.StartBuild(isCustomReason: false, EForbidReasonType.Common, null);
		FunctionModuleForbidHelper.AddDefaultFlyMsgForbidActionsToBuildingReason();
		HideShowPetForbidAction action = ClassManager.Get<HideShowPetForbidAction>();
		reasonBuilder.AddForbidAction(EForbidModuleType.Pet, action);
		ForbidReason reason = reasonBuilder.FinishBuild();
		TryRegisterForbidReason(reason);
	}

	private void UnRegisterForbidReason(ForbidReason reason)
	{
		foreach (EForbidModuleType forbidModule in reason.forbidModules)
		{
			if (m_ModuleForbidDic.TryGetValue(forbidModule, out var value))
			{
				value.EndForbid(reason);
			}
		}
		if (reason.isCustomReason)
		{
			m_CustomForbidReasonDic.Remove(reason.customReasonType);
		}
		else
		{
			m_ForbidReasonDic.Remove(reason.reasonType);
		}
		ClassManager.Free(reason);
	}

	private void Forbid(EForbidModuleType moduleType, ForbidReason reason)
	{
		if (moduleType != EForbidModuleType.None && moduleType != EForbidModuleType.MaxValue && reason.forbidModules.Add(moduleType))
		{
			if (!m_ModuleForbidDic.TryGetValue(moduleType, out var value))
			{
				value = ClassManager.Get<FunctionModuleForbid>();
				value.Init(moduleType);
				m_ModuleForbidDic.Add(moduleType, value);
			}
			value.Forbid(reason);
		}
	}

	private void EndForbid(EForbidModuleType moduleType, ForbidReason reason)
	{
		if (moduleType != EForbidModuleType.None && moduleType != EForbidModuleType.MaxValue && m_ModuleForbidDic.TryGetValue(moduleType, out var value) && reason.forbidModules.Contains(moduleType))
		{
			value.EndForbid(reason);
			reason.forbidModules.Remove(moduleType);
		}
	}
}
