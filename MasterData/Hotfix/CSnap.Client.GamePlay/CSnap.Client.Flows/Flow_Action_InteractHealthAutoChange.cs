using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("交互物健康值自动改变", 0)]
[Category("服务端/关卡/关卡Action/交互物")]
public class Flow_Action_InteractHealthAutoChange : Flow_Action_Base
{
	[Header("InteractInstance表ID， -1为不指定")]
	public int InstanceId = -1;

	[Header("每秒改变量（正负）")]
	public int ChangeValue;

	public override string name => $"健康值每秒自动改变{ChangeValue} \n 交互物:{TargetEventName} id{InstanceId}";
}
