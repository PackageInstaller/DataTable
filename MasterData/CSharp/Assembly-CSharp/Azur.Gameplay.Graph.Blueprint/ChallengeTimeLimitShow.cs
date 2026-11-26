using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("87CEEB")]
[Name("【挑战目标】 限时挑战开启", 0)]
[Category("世界/通用/挑战目标")]
[Description("【挑战目标】 限时挑战开启")]
public class ChallengeTimeLimitShow : ChallengeTargetFlowNode
{
	[Name("倒计时时间", 0)]
	public BBParameter<float> TimeLimit;

	[Name("警戒线时间", 0)]
	public BBParameter<float> DeadLineTime;

	[Name("开始提示文字key", 0)]
	public BBParameter<string> startTipKey;

	[Name("手动Tick", 0)]
	public bool ManuelUpdate = true;

	[Name("播放动效后才开始倒计时", 0)]
	public bool UpdateAfterStartAnim = true;

	private FlowOutput m_Out;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnInput);
		m_Out = AddFlowOutput("计时结束");
	}

	private void OnInput(Flow f)
	{
		m_ChallengeHandle = AzurWorld.ChallengeMgr.ShowChallengeTarget(ChallengeKey);
		m_ChallengeHandle.StartTimer(new TimeLimitInitData
		{
			TimeLimit = TimeLimit.value,
			DeadLineTime = DeadLineTime.value,
			manuelUpdate = ManuelUpdate,
			updateAfterStartAnim = UpdateAfterStartAnim,
			startTipKey = startTipKey?.value
		}, autoRun: true, OnTimeEnd);
	}

	protected override void OnStop()
	{
		m_ChallengeHandle.StopTimer(immediate: true);
		base.OnStop();
	}

	private void OnTimeEnd()
	{
		m_Out.Call(default);
	}
}
