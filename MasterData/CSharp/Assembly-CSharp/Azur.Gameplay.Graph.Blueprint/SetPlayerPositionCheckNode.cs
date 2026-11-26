using System;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
[Color("FBFF88")]
[Name("设置玩家坠落检测", 0)]
[Category("世界/通用")]
[Description("开启或关闭主控玩家的无限下落检测。关闭后应在安全位置恢复；蓝图停止时自动恢复本节点关闭的检测。")]
public class SetPlayerPositionCheckNode : WorldFlowNode
{
	private ValueInput<bool> m_Check;

	private FlowOutput m_Out;

	private bool m_HasDisabled;

	protected override void RegisterPorts()
	{
		m_Check = AddValueInput<bool>("开启检测").SetDefaultAndSerializedValue(v: true);
		m_Out = AddFlowOutput("Out");
		AddFlowInput("In", OnInput);
	}

	private void OnInput(Flow flow)
	{
		bool value = m_Check.value;
		AzurWorld.positionMgr.CheckPlayerPos(value);
		m_HasDisabled = !value;
		m_Out.Call(flow);
	}

	protected override void OnStop()
	{
		if (m_HasDisabled)
		{
			m_HasDisabled = false;
			AzurWorld.positionMgr.CheckPlayerPos(check: true);
		}
	}
}
