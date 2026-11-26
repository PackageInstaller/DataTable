using Azur.Gameplay.Core;
using Azur.Gameplay.PlayerModule;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("当变身奇波状态改变时", 0)]
[Category("世界/解谜")]
[Description("当变身奇波状态改变时触发")]
public class OnTransformMonsterStateChangeEvent : WorldFlowNode
{
	private FlowOutput m_EnterStateOutput;

	private FlowOutput m_LeaveStateOutput;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnInput);
		m_EnterStateOutput = AddFlowOutput("变身奇波");
		m_LeaveStateOutput = AddFlowOutput("脱离变身");
	}

	private void OnInput(Flow f)
	{
		AddListener();
	}

	protected override void OnStop()
	{
		RemoveListener();
	}

	private void AddListener()
	{
		RemoveListener();
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ETransformMonsterEvent, OnTransformMonster);
	}

	private void RemoveListener()
	{
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ETransformMonsterEvent, OnTransformMonster);
	}

	private void OnTransformMonster(EPlayerEvent id, VarList args = null)
	{
		if (id == EPlayerEvent.ETransformMonsterEvent && args != null)
		{
			if (args.GetInt(0) > 0)
			{
				m_EnterStateOutput.Call(default);
			}
			else
			{
				m_LeaveStateOutput.Call(default);
			}
		}
	}
}
