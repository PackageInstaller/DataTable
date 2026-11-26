using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("大世界清场（通过Aoi屏蔽）", 0)]
[Category("世界/通用/表现")]
[Description("【这是一个技术节点,如果不确认这个节点的实际功能,请先询问程序】\n通过aoi屏蔽进入来清场部分大世界对象")]
public class WorldClearWithAoiDisable : WorldFlowNode
{
	[Name("进阶模式", 0)]
	public bool advancedMode;

	[Name("清场内容", 0)]
	[ShowIf("advancedMode", 1, false)]
	public List<EAOICheckType> checkTypes = new List<EAOICheckType>();

	private FlowOutput m_Out;

	private bool m_HasCleared;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnInput);
		AddFlowInput("Stop", OnStopInput);
		m_Out = AddFlowOutput("Out");
	}

	protected override void OnStart()
	{
		m_HasCleared = false;
	}

	private void OnInput(Flow flow)
	{
		if (SetAOIDisable(disable: true))
		{
			if (!m_HasCleared)
			{
				DispatchWorldClearState(active: true);
			}
			m_HasCleared = true;
		}
		m_Out.Call(flow);
	}

	private void OnStopInput(Flow flow)
	{
		StopClearing();
	}

	protected override void OnStop()
	{
		StopClearing();
	}

	private void StopClearing()
	{
		if (m_HasCleared)
		{
			SetAOIDisable(disable: false);
			m_HasCleared = false;
			DispatchWorldClearState(active: false);
		}
	}

	private static void DispatchWorldClearState(bool active)
	{
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnWorldClearStateChanged, VarList.Get() < active);
	}

	private bool SetAOIDisable(bool disable)
	{
		WorldAOIMgr aOI = AzurWorld.AOI;
		if (aOI == null)
		{
			return false;
		}
		if (!advancedMode)
		{
			aOI.SetAllDisable(disable, EAOIDisableType.ExceptIgnore, EAOIDisableReason.Blueprint);
			return true;
		}
		foreach (EAOICheckType checkType in checkTypes)
		{
			aOI.SetCheckTypeDisable(disable, checkType, EAOIDisableType.ExceptIgnore, EAOIDisableReason.Blueprint);
		}
		return true;
	}
}
