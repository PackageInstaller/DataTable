using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("播放or结束 单例场景特效", 0)]
[Category("世界/通用/表现")]
[Description("播放or结束 单例场景特效")]
public class PlaySingleletonEffect : WorldFlowNode
{
	[Name("特效", 0)]
	public SceneEffectHelper.ESingleletonEffect effectType;

	[Name("播放/结束", 0)]
	public bool show = true;

	private FlowOutput m_Out;

	private bool m_HasShown;

	protected override void RegisterPorts()
	{
		m_Out = AddFlowOutput("Out");
		AddFlowInput("In", OnInput);
	}

	private void OnInput(Flow f)
	{
		SceneEffectHelper.ShowEffect(effectType, show);
		m_HasShown = show;
		m_Out.Call(f);
	}

	protected override void OnStop()
	{
		if (m_HasShown)
		{
			SceneEffectHelper.ShowEffect(effectType, show: false);
			m_HasShown = false;
		}
	}
}
