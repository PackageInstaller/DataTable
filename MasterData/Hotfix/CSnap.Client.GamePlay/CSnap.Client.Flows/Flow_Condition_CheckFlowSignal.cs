using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("检查关卡信号", 0)]
[Category("关卡Trigger")]
public class Flow_Condition_CheckFlowSignal : Flow_Condition_Base
{
	[Header("信号ID")]
	public BBParameter<int> SignalId = 0;

	[Header("信号参数, -1不比较参数")]
	public BBParameter<int> IntParam = 0;

	public override string name => $"监听信号:{SignalId}, 参数:{IntParam}";
}
