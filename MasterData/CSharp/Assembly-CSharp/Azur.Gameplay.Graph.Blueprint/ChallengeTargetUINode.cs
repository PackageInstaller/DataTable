using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("87CEEB")]
[Name("【挑战目标】 操作UI", 0)]
[Category("世界/通用/挑战目标")]
[Description("【挑战目标】 操作UI")]
public class ChallengeTargetUINode : WorldFlowNode
{
	[Name("开始动画类型", 0)]
	public ChallengeConst.EChallengeStartPageType type;

	[Name("结算类型", 0)]
	public EChallengeSettleSource settleSource;

	[Name("玩法结算动画是否成功", 0)]
	private ValueInput<bool> m_Success;

	private FlowOutput m_Output;

	protected override void RegisterPorts()
	{
		AddFlowInput("播放玩法开始", OnPlayStartAnim);
		AddFlowInput("播放玩法结算", OnPlaySettleAnim);
		m_Output = AddFlowOutput("Out");
	}

	private void OnPlayStartAnim(Flow flow)
	{
		AzurWorld.ChallengeMgr.PlayStartAnim(type);
		m_Output.Call(flow);
	}

	private void OnPlaySettleAnim(Flow flow)
	{
		AzurWorld.ChallengeMgr.ShowChallengeSettle(m_Success.value, settleSource);
		m_Output.Call(flow);
	}
}
