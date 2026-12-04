using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("发送关卡信号", 0)]
[Category("关卡Action")]
public class Flow_Action_SendFlowSignal : Flow_Action_Base
{
	[Header("信号ID")]
	public BBParameter<int> SignalId = 0;

	[Header("信号参数")]
	public BBParameter<int> IntParam = 0;

	public override string name => $"发送信号:{SignalId}, 参数:{IntParam}";
}
