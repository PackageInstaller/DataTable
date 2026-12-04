using System.Collections.Generic;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("引导界面屏蔽DS触发引导", 0)]
[Category("客户端/引导操作")]
public class Flow_Guide_Condition_PanelBlockDSTrigger : Flow_Guide_Condition_Base
{
	[Header("当这些界面开启的情况下，屏蔽ds发送的提示")]
	public List<string> guideBlockPanelNameList = new List<string>();

	public override string name => "引导界面屏蔽DS触发引导";

	protected override void InitMessageListener()
	{
		base.InitMessageListener();
		Signals.Get<FlowGuideSetBlockDSPanelListSignal>().Dispatch(guideBlockPanelNameList);
	}

	protected override void ClearMessageListener()
	{
		base.ClearMessageListener();
		Signals.Get<FlowGuideSetBlockDSPanelListSignal>().Dispatch(null);
	}
}
