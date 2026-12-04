using System.Collections.Generic;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("引导全局触发看板娘", 0)]
[Category("客户端/引导条件")]
[Color("4a86e8")]
public class Flow_Guide_Condition_DialogControl : Flow_Guide_Condition_Base
{
	public Dictionary<(int, int), (int, int)> DialogWithGuideList = new Dictionary<(int, int), (int, int)>();

	public override string name => "引导全局触发看板娘" + GetJumpPoint();

	protected override void RegisterPorts()
	{
		mInput = AddFlowInput("INPUT", PointerIn, "In");
	}

	protected override void InitMessageListener()
	{
		base.InitMessageListener();
		Signals.Get<FlowGuideSetCurrentStepSignal>().AddListener(CallDialogOpen);
		List<int> list = new List<int>();
		foreach (KeyValuePair<(int, int), (int, int)> dialogWithGuide in DialogWithGuideList)
		{
			list.Add(dialogWithGuide.Value.Item1);
		}
	}

	protected override void ClearMessageListener()
	{
		base.ClearMessageListener();
		Signals.Get<FlowGuideSetCurrentStepSignal>().RemoveListener(CallDialogOpen);
	}

	private void CallDialogOpen(int groupId, int stepId)
	{
		Log($"[FlowGuideDialogControl] groupId:{groupId} stepId:{stepId}");
	}
}
