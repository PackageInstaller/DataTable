using Azur.Gameplay.PhysicsSimulation;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("设置物理模拟模式", 0)]
[Category("世界/通用")]
[Description("【这是一个技术节点,如果不确认这个节点的实际功能,请先询问程序】\n用于需要暂时打开unity物理模拟的场合")]
public class SetPhysicsSimulationMode : WorldFlowNode
{
	public ESimulationMode targetMode = ESimulationMode.UnityFixedUpdate;

	private FlowOutput m_Output;

	private bool m_HasSet;

	private ESimulationMode m_PrevMode;

	protected override void RegisterPorts()
	{
		AddFlowInput("设置物理模式", SetPhysicsMode);
		AddFlowInput("重置", OnResetIn);
		m_Output = AddFlowOutput("out");
	}

	protected override void OnStop()
	{
		ResetPhysicsMode();
	}

	private void SetPhysicsMode(Flow flow)
	{
		if (targetMode == Singleton<PhysicsSimulationManager>.Instance.simulationMode)
		{
			flow.Call(m_Output);
			return;
		}
		m_PrevMode = Singleton<PhysicsSimulationManager>.Instance.simulationMode;
		Singleton<PhysicsSimulationManager>.Instance.SetSimulationMode(targetMode);
		m_HasSet = true;
		flow.Call(m_Output);
	}

	private void OnResetIn(Flow flow)
	{
		ResetPhysicsMode();
	}

	private void ResetPhysicsMode()
	{
		if (m_HasSet && m_PrevMode != Singleton<PhysicsSimulationManager>.Instance.simulationMode)
		{
			Singleton<PhysicsSimulationManager>.Instance.SetSimulationMode(m_PrevMode);
		}
	}
}
