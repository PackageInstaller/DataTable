using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("FF2211")]
[Name("【通用玩法】 重置", 0)]
[Category("世界/玩法")]
[Description("会先尝试停止玩法并重置,如果玩法并没有进行,则仅重置客户端表现\n如果想只停止 使用 【通用玩法】 停止")]
public class PlayableUnitReset : WorldFlowNode
{
	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
	}

	private void OnFlowInput(Flow flow)
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit != null && (!playableUnit.IsFinish() || playableUnit.isRunning))
		{
			PlayableUnitHelper.ResetPlayableUnit(playableUnit);
		}
	}
}
