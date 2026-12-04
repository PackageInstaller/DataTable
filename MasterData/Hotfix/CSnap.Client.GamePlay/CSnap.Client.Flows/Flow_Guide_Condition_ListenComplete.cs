using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("引导监听引导节点完成", 0)]
[Category("客户端/引导条件")]
[Color("4a86e8")]
public class Flow_Guide_Condition_ListenComplete : Flow_Guide_Condition_Base
{
	public override string name => $"监听Id为【{GuideGroupId}】的引导完成" + GetJumpPoint();

	protected override void RegisterPorts()
	{
		mOutput = AddFlowOutput("触发", "Out");
	}

	protected override void InitMessageListener()
	{
		base.InitMessageListener();
		Signals.Get<FlowGuideCompleteSignal>().AddListener(CallBack);
	}

	protected override void ClearMessageListener()
	{
		base.ClearMessageListener();
		Signals.Get<FlowGuideCompleteSignal>().RemoveListener(CallBack);
	}

	private void CallBack(int guideCompleteId, bool _)
	{
		if (guideCompleteId == GuideGroupId)
		{
			Signals.Get<FlowGuideCompleteSignal>().RemoveListener(CallBack);
			OnSuccess();
		}
	}
}
