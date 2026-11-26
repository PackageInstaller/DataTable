using System;
using Azur.Gameplay.WorldPlayable;
using Azur.Gameplay.WorldPlayable.FarmOneStroke;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
[Name("种田一笔画 操作限制", 0)]
[Category("世界/玩法")]
[Description("屏蔽或恢复种田一笔画期间的战斗操作与功能快捷键，保留移动、视角、对话和铲除输入；节点不保存运行时状态，可在蓝图任意位置使用")]
public class PlayableFarmOneStrokeControlLimit : WorldFlowNode
{
	private FlowOutput m_OnLimitComplete;

	private FlowOutput m_OnRecoveryComplete;

	protected override void RegisterPorts()
	{
		AddFlowInput("屏蔽", OnLimitInput);
		AddFlowInput("恢复", OnRecoveryInput);
		m_OnLimitComplete = AddFlowOutput("屏蔽完成");
		m_OnRecoveryComplete = AddFlowOutput("恢复完成");
	}

	private void OnLimitInput(Flow flow)
	{
		SetControlLimit(limit: true, "蓝图屏蔽");
		m_OnLimitComplete?.Call(flow);
	}

	private void OnRecoveryInput(Flow flow)
	{
		SetControlLimit(limit: false, "蓝图恢复");
		m_OnRecoveryComplete?.Call(flow);
	}

	protected override void OnStop()
	{
		SetControlLimit(limit: false, "蓝图停止", reportMissingModule: false);
		base.OnStop();
	}

	private void SetControlLimit(bool limit, string reason, bool reportMissingModule = true)
	{
		PlayableModuleComponent playableModuleComponent = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _)?.GetComponent<PlayableModuleComponent>();
		if (playableModuleComponent != null && playableModuleComponent.TryGetPlayableModule<FarmOneStroke>(out var module))
		{
			module.SetControlLimit(limit, reason);
		}
	}
}
