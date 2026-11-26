using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("FBFF88")]
[Name("【通用玩法】 失败后显示追踪标记", 0)]
[Category("世界/玩法")]
[Description("失败后显示追踪标记")]
public class PlayableShowFailIcon : WorldFlowNode
{
	[Name("入口index", 0)]
	public BBParameter<int> m_EntranceIndex;

	[Name("显示时长", 0)]
	public BBParameter<float> m_Duration = 10f;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnInput);
	}

	private void OnInput(Flow f)
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit != null)
		{
			PlayableScreenUIComponent playableScreenUIComponent = playableUnit.GetComponent<PlayableScreenUIComponent>();
			if (playableScreenUIComponent == null)
			{
				playableScreenUIComponent = playableUnit.AddComponent<PlayableScreenUIComponent>();
			}
			playableScreenUIComponent.SetPlayableFailIconInfo(m_EntranceIndex.value, m_Duration.value);
		}
	}
}
