using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("检测发生交互状态变化", 0)]
[Category("服务端/关卡trigger/交互物")]
public class Flow_Condition_InteractHandleStateChange : Flow_Condition_Base
{
	[Header("InteractInstance表ID， -1为不指定")]
	public int InstanceId = -1;

	public override string name => $"检测发生交互状态变化 \n交互物:{CheckEventName} id{InstanceId}";
}
