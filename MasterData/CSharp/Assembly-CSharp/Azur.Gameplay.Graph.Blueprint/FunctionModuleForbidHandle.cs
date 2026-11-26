using System;
using System.Collections.Generic;
using Azur.Gameplay.FunctionModuleForbid;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[HasRefreshButton]
[Name("禁用功能模块", 0)]
[Category("世界/通用")]
[Description("开关功能禁用")]
public class FunctionModuleForbidHandle : WorldFlowNode
{
	public enum EForbidOperationMode
	{
		WhiteList,
		BlackList
	}

	[ShowIf("forbidOperationMode", 0, false)]
	[Name("禁用除外的模块", 0)]
	public List<EForbidModuleType> dontForbidModules;

	[ShowIf("forbidOperationMode", 1, false)]
	[Name("禁用的模块", 0)]
	public List<EForbidModuleType> forbidModules;

	[Name("禁用模式", 0)]
	public EForbidOperationMode forbidOperationMode;

	private FlowOutput m_Output;

	private bool m_IsForbid;

	[Name("需要自定义拒绝行为的模块", 0)]
	public List<EForbidModuleType> customReqActionModules;

	private List<EForbidModuleType> m_OutputModuleTypes = new List<EForbidModuleType>();

	private List<FlowOutput> m_CustomReqActionOutputs = new List<FlowOutput>();

	private Dictionary<EForbidModuleType, Action> m_CustomReqActions;

	protected override void RegisterPorts()
	{
		AddFlowInput("禁用", OnForbid);
		AddFlowInput("停止禁用", OnForbidEnd);
		m_Output = AddFlowOutput("Out");
		if (customReqActionModules == null || customReqActionModules.Count <= 0)
		{
			return;
		}
		m_OutputModuleTypes.Clear();
		m_CustomReqActionOutputs.Clear();
		foreach (EForbidModuleType customReqActionModule in customReqActionModules)
		{
			if ((forbidOperationMode != EForbidOperationMode.WhiteList || !dontForbidModules.Contains(customReqActionModule)) && (forbidOperationMode != EForbidOperationMode.BlackList || forbidModules.Contains(customReqActionModule)))
			{
				FlowOutput item = AddFlowOutput($"{customReqActionModule}\n功能被尝试使用时");
				m_OutputModuleTypes.Add(customReqActionModule);
				m_CustomReqActionOutputs.Add(item);
			}
		}
	}

	private void OnForbid(Flow f)
	{
		Forbid();
		m_Output.Call(f);
	}

	private void OnForbidEnd(Flow f)
	{
		EndForbid();
		m_Output.Call(f);
	}

	protected override void OnStart()
	{
		RegisterBlueprintForbidReason();
		RegisterCustomActions();
	}

	protected override void OnStop()
	{
		if (m_IsForbid)
		{
			EndForbid();
		}
		UnregisterCustomActions();
	}

	private void Forbid()
	{
		if (forbidOperationMode == EForbidOperationMode.WhiteList)
		{
			for (int i = 1; i < 25; i++)
			{
				EForbidModuleType eForbidModuleType = (EForbidModuleType)i;
				if (dontForbidModules == null || !dontForbidModules.Contains(eForbidModuleType))
				{
					AzurWorld.FunctionModuleForbidMgr.Forbid(eForbidModuleType, EForbidReasonType.Blueprint);
					m_IsForbid = true;
				}
			}
			return;
		}
		foreach (EForbidModuleType forbidModule in forbidModules)
		{
			if (forbidModule > EForbidModuleType.None && forbidModule < EForbidModuleType.MaxValue)
			{
				AzurWorld.FunctionModuleForbidMgr.Forbid(forbidModule, EForbidReasonType.Blueprint);
				m_IsForbid = true;
			}
		}
	}

	private void EndForbid()
	{
		if (forbidOperationMode == EForbidOperationMode.WhiteList)
		{
			for (int i = 1; i < 25; i++)
			{
				EForbidModuleType eForbidModuleType = (EForbidModuleType)i;
				if (dontForbidModules == null || !dontForbidModules.Contains(eForbidModuleType))
				{
					AzurWorld.FunctionModuleForbidMgr.EndForbid(eForbidModuleType, EForbidReasonType.Blueprint);
				}
			}
		}
		else
		{
			foreach (EForbidModuleType forbidModule in forbidModules)
			{
				if (forbidModule > EForbidModuleType.None && forbidModule < EForbidModuleType.MaxValue)
				{
					AzurWorld.FunctionModuleForbidMgr.EndForbid(forbidModule, EForbidReasonType.Blueprint);
				}
			}
		}
		m_IsForbid = false;
	}

	private void RegisterBlueprintForbidReason()
	{
		if (!AzurWorld.FunctionModuleForbidMgr.TryGetForbidReason(isCustomReason: false, EForbidReasonType.Blueprint, null, out var reason))
		{
			ForbidReasonBuilder reasonBuilder = AzurWorld.FunctionModuleForbidMgr.reasonBuilder;
			reasonBuilder.StartBuild(isCustomReason: false, EForbidReasonType.Blueprint, null);
			FunctionModuleForbidHelper.AddDefaultFlyMsgForbidActionsToBuildingReason();
			HideShowPetForbidAction action = ClassManager.Get<HideShowPetForbidAction>();
			reasonBuilder.AddForbidAction(EForbidModuleType.Pet, action);
			if (ForbidModuleContains(EForbidModuleType.MountFly))
			{
				HideShowMountFlyBtnAction action2 = ClassManager.Get<HideShowMountFlyBtnAction>();
				reasonBuilder.AddForbidAction(EForbidModuleType.MountFly, action2);
			}
			if (ForbidModuleContains(EForbidModuleType.Mount))
			{
				LeaveMountAction action3 = ClassManager.Get<LeaveMountAction>();
				reasonBuilder.AddForbidAction(EForbidModuleType.Mount, action3);
			}
			if (ForbidModuleContains(EForbidModuleType.PamiMailBox))
			{
				reasonBuilder.AddCloseUIPageAction(EForbidModuleType.PamiMailBox, "pagePamiMailbox");
			}
			reason = reasonBuilder.FinishBuild();
			if (!AzurWorld.FunctionModuleForbidMgr.TryRegisterForbidReason(reason))
			{
				ClassManager.Free(reason);
			}
		}
	}

	private void RegisterCustomActions()
	{
		if (!AzurWorld.FunctionModuleForbidMgr.TryGetForbidReason(isCustomReason: false, EForbidReasonType.Blueprint, null, out var reason))
		{
			return;
		}
		if (m_CustomReqActions == null)
		{
			m_CustomReqActions = new Dictionary<EForbidModuleType, Action>();
		}
		if (m_CustomReqActionOutputs.Count != m_OutputModuleTypes.Count)
		{
			return;
		}
		for (int i = 0; i < m_CustomReqActionOutputs.Count; i++)
		{
			EForbidModuleType eForbidModuleType = m_OutputModuleTypes.get_Item(i);
			FlowOutput output = m_CustomReqActionOutputs.get_Item(i);
			if (!reason.TryGetForbidAction<BlueprintCustomAction>(eForbidModuleType, out var action))
			{
				action = ClassManager.Get<BlueprintCustomAction>();
				reason.AddForbidAction(eForbidModuleType, action);
			}
			Action action2 = () =>
			{
				output.Call(default);
			};
			BlueprintCustomAction blueprintCustomAction = action;
			blueprintCustomAction.onReqRefuseAction = (Action)Delegate.Combine(blueprintCustomAction.onReqRefuseAction, action2);
			m_CustomReqActions.set_Item(eForbidModuleType, action2);
		}
	}

	private void UnregisterCustomActions()
	{
		if (!AzurWorld.FunctionModuleForbidMgr.TryGetForbidReason(isCustomReason: false, EForbidReasonType.Blueprint, null, out var reason) || m_CustomReqActions == null)
		{
			return;
		}
		foreach (KeyValuePair<EForbidModuleType, Action> customReqAction in m_CustomReqActions)
		{
			if (reason.TryGetForbidAction<BlueprintCustomAction>(customReqAction.Key, out var action) && m_CustomReqActions.TryGetValue(customReqAction.Key, out var value))
			{
				BlueprintCustomAction blueprintCustomAction = action;
				blueprintCustomAction.onReqRefuseAction = (Action)Delegate.Remove(blueprintCustomAction.onReqRefuseAction, value);
			}
		}
		m_CustomReqActions.Clear();
	}

	private bool ForbidModuleContains(EForbidModuleType moduleType)
	{
		if (forbidOperationMode != EForbidOperationMode.BlackList || !forbidModules.Contains(moduleType))
		{
			if (forbidOperationMode == EForbidOperationMode.WhiteList)
			{
				return !dontForbidModules.Contains(moduleType);
			}
			return false;
		}
		return true;
	}
}
