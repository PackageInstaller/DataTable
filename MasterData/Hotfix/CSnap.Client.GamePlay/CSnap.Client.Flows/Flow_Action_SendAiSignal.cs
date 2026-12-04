using System.ComponentModel;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("发送AI信号", 0)]
[System.ComponentModel.Category("关卡Action")]
public class Flow_Action_SendAiSignal : Flow_Action_Base
{
	[Header("信号量, 必填")]
	public BBParameter<int> SignalValue = 0;

	[Header("AI的EventName， 必填")]
	public string AiEventName = string.Empty;

	[Header("AI的InstanceId， 必填")]
	public int TargetInstanceid = -1;

	public override string name => $"发送AI信号:{SignalValue}, 目标:{AiEventName} Id:{TargetInstanceid} 信号量:{SignalValue}";
}
