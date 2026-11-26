using System;
using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
[Color("87CEEB")]
[Name("【玩法通用UI】播放玩法开始/结束", 0)]
[Category("世界/玩法流程/通用UI")]
[Description("播放玩法UI动画,目前沿用之前的挑战目标UI")]
public class PlayableUICommonNode : BasePlayableFlowNode
{
	[Name("玩法开始动画类型", 0)]
	public ChallengeConst.EChallengeStartPageType type;

	[Name("玩法结算动画是否成功", 0)]
	private ValueInput<bool> m_Success;

	protected override void RegisterPorts()
	{
		AddFlowInput("播放玩法开始", OnPlayStartAnim);
		AddFlowInput("播放玩法结算", OnPlaySettleAnim);
		m_Success = AddValueInput<bool>("成功结算");
	}

	private void OnPlayStartAnim(Flow f)
	{
		Playable?.AddComponent<PlayableChallengeStartComponent>()?.ShowChallengeStart((int)type);
	}

	private void OnPlaySettleAnim(Flow f)
	{
		Playable?.AddComponent<PlayableChallengeResultComponent>()?.ShowChallengeResult(m_Success.value);
	}
}
