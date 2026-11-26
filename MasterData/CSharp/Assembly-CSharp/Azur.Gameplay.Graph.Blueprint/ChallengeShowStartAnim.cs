using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("87CEEB")]
[Name("【挑战目标】 播放开始动画", 0)]
[Category("世界/通用/挑战目标")]
[Description("【挑战目标】 播放开始动画")]
public class ChallengeShowStartAnim : WorldFlowNode
{
	[Name("动画", 0)]
	public ChallengeConst.EChallengeStartPageType type;

	[Name("是否显示顶部提示", 0)]
	public bool isShowTopTip;

	private ValueInput<int> m_LastTime;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnInput);
		if (isShowTopTip)
		{
			m_LastTime = AddValueInput<int>("剩余时间");
		}
	}

	private void OnInput(Flow f)
	{
		int lastTime = m_LastTime?.value ?? 0;
		AzurWorld.ChallengeMgr.PlayStartAnim(type, isShowTopTip, lastTime);
	}
}
