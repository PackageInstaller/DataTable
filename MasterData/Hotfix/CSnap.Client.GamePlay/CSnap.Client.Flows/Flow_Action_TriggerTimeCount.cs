using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("触发倒计时", 0)]
[Category("服务端/关卡")]
public class Flow_Action_TriggerTimeCount : Flow_Action_Base
{
	[Header("TipsId")]
	public BBParameter<int> tipsId;

	[Header("持续时间(秒)")]
	public BBParameter<float> timeSec;

	[Header("操作类型")]
	public FlowEnum_CommonOpenClose OperType = FlowEnum_CommonOpenClose.Open;
}
