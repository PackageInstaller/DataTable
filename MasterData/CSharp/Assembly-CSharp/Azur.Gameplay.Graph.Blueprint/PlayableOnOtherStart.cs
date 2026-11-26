using System;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Obsolete]
[Name("【通用玩法】 当其他玩法开始 Or 结束【已弃用】", 0)]
[Category("世界/玩法")]
[Description("【已弃用,无效节点】\n用于其他玩法开始时屏蔽入口")]
public class PlayableOnOtherStart : WorldEventNode
{
	private FlowOutput m_OnOhterStart;

	private FlowOutput m_OnOhterStop;

	protected override void RegisterPorts()
	{
		m_OnOhterStart = AddFlowOutput("其他玩法开始");
		m_OnOhterStop = AddFlowOutput("其他玩法结束");
	}

	protected override void OnStart()
	{
		_ = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _)?.node;
	}

	protected override void OnStop()
	{
		_ = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _)?.node;
	}

	private void OnOtherPlayableStart(PlayableUnit other)
	{
		m_OnOhterStart.Call(Flow.New);
	}

	private void OnOtherPlayableStop(PlayableUnit other)
	{
		m_OnOhterStop.Call(Flow.New);
	}
}
