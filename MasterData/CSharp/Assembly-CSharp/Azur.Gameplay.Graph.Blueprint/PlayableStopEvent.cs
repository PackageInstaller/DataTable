using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("【通用玩法】 玩法结束时", 0)]
[Category("世界/玩法")]
[Description("通用玩法的起点，从这里开始往后执行")]
public class PlayableStopEvent : WorldEventNode
{
	private FlowOutput m_Success;

	private FlowOutput m_Fail;

	private FlowOutput m_Then;

	protected override void RegisterPorts()
	{
		m_Success = AddFlowOutput("成功");
		m_Fail = AddFlowOutput("失败");
		m_Then = AddFlowOutput("Then");
	}

	protected override void OnStart()
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit != null && playableUnit.node != null)
		{
			playableUnit.node.OnPlayableStopEvent += OnRealStop;
		}
	}

	protected override void OnStop()
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit != null && playableUnit.node != null)
		{
			playableUnit.node.OnPlayableStopEvent -= OnRealStop;
		}
	}

	private void OnRealStop(PlayableUnit unit)
	{
		Flow f = default;
		if (unit.stateComplete)
		{
			m_Success.Call(f);
		}
		else
		{
			m_Fail.Call(f);
		}
		m_Then.Call(f);
	}
}
