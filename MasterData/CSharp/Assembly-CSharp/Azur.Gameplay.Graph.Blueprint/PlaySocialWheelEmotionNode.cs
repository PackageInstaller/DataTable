using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.Modules.BigWorld.SocialWheel;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("播放社交轮盘表情", 0)]
[Category("世界/通用/表现")]
[Description("按 social_wheel 表 ID 播放表情；多人副本对团队内每个玩家本地播放，单人仅主控")]
public class PlaySocialWheelEmotionNode : WorldFlowNode
{
	private FlowOutput m_Out;

	private ValueInput<uint> m_EmotionIndex;

	[Name("表情ID(面板)", 0)]
	public BBParameter<uint> emotionIndexBox;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		m_Out = AddFlowOutput("Out");
		m_EmotionIndex = AddValueInput<uint>("表情ID");
	}

	private void OnFlowInput(Flow flow)
	{
		uint num = (m_EmotionIndex.isConnected ? m_EmotionIndex.value : emotionIndexBox.value);
		if (num == 0)
		{
			m_Out.Call(flow);
			return;
		}
		SocialWheelPerformFacade.PlayLocalForTeamMembers((int)num);
		m_Out.Call(flow);
	}
}
