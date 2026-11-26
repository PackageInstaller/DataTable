using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("解谜物件操作", 0)]
[Category("WorldNodes/Puzzle/Puzzle Operate")]
[Description("对解谜物件进行一些操作")]
public class PuzzleOperateNode : WorldFlowNode
{
	[Name("更多操作", 0)]
	[GatherPortsCallback]
	public bool Advanced;

	private FlowInput m_PauseSkillTriggerInput;

	private FlowInput m_OpenSkillTriggerInput;

	private FlowInput m_ForceDisableInteractInput;

	private FlowOutput m_FlowOutput;

	protected override void RegisterPorts()
	{
		m_OpenSkillTriggerInput = AddFlowInput("开启技能触发", OnOpenSkillTrigger);
		m_PauseSkillTriggerInput = AddFlowInput("关闭技能触发", OnCloseSkillTrigger);
		if (Advanced)
		{
			m_ForceDisableInteractInput = AddFlowInput("设置无法交互（无Hud及快捷键提示）", OnForceDisableInteractTriggered);
		}
		m_FlowOutput = AddFlowOutput("Out");
	}

	private void OnCloseSkillTrigger(Flow flow)
	{
		WorldPuzzleOperateArgs worldPuzzleOperateArgs = ClassManager.Get<WorldPuzzleOperateArgs>();
		worldPuzzleOperateArgs.operateType = EWorldPuzzleOperateType.CloseSkillTrigger;
		entity.entity.Transmit(ETransmitType.PuzzleOperate, worldPuzzleOperateArgs);
		worldPuzzleOperateArgs.Free();
		m_FlowOutput.Call(flow);
	}

	private void OnOpenSkillTrigger(Flow flow)
	{
		WorldPuzzleOperateArgs worldPuzzleOperateArgs = ClassManager.Get<WorldPuzzleOperateArgs>();
		worldPuzzleOperateArgs.operateType = EWorldPuzzleOperateType.OpenSkillTrigger;
		entity.entity.Transmit(ETransmitType.PuzzleOperate, worldPuzzleOperateArgs);
		worldPuzzleOperateArgs.Free();
		m_FlowOutput.Call(flow);
	}

	private void OnForceDisableInteractTriggered(Flow f)
	{
		WorldPuzzleOperateArgs worldPuzzleOperateArgs = ClassManager.Get<WorldPuzzleOperateArgs>();
		worldPuzzleOperateArgs.operateType = EWorldPuzzleOperateType.DisablePuzzleInteract;
		entity.entity.Transmit(ETransmitType.PuzzleOperate, worldPuzzleOperateArgs);
		worldPuzzleOperateArgs.Free();
		m_FlowOutput.Call(f);
	}
}
