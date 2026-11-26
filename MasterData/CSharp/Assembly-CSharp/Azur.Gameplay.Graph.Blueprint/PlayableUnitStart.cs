using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("【通用玩法】 玩法开始时", 0)]
[Category("世界/玩法")]
[Description("通用玩法的起点，从这里开始往后执行")]
public class PlayableUnitStart : WorldEventNode
{
	private FlowOutput m_Out;

	protected override void RegisterPorts()
	{
		m_Out = AddFlowOutput("Out");
	}

	protected override void OnStart()
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit != null && playableUnit.node != null)
		{
			playableUnit.node.OnPlayableStartEvent += OnRealStart;
		}
	}

	protected override void OnStop()
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit != null && playableUnit.node != null)
		{
			playableUnit.node.OnPlayableStartEvent -= OnRealStart;
		}
	}

	private void OnRealStart(PlayableUnit unit)
	{
		m_Out.Call(Flow.New);
	}
}
