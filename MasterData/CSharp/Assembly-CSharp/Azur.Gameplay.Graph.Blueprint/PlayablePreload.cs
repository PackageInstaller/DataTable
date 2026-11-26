using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("FBFF88")]
[Name("【通用玩法】预加载", 0)]
[Category("世界/玩法")]
[Description("预加载所有对象并隐藏")]
public class PlayablePreload : WorldFlowNode
{
	private FlowOutput m_Out;

	private Flow m_Flow;

	protected override void RegisterPorts()
	{
		AddFlowInput("预加载", OnInput);
		m_Out = AddFlowOutput("全部加载完毕");
	}

	private void OnInput(Flow f)
	{
		PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _)?.PreloadAll(OnAllEntityLoadDone);
		m_Flow = f;
	}

	private void OnAllEntityLoadDone()
	{
		m_Out?.Call(m_Flow);
	}

	protected override void OnStop()
	{
		PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _)?.StopPreload();
	}
}
