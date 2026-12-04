using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("摧毁交互物", 0)]
[Category("服务端/关卡/关卡Action/交互物")]
public class Flow_Action_DespawnInteract : Flow_Action_Base
{
	[Header("InteractInstance表ID， -1为不指定")]
	public int InstanceId = -1;

	public override string name => $"摧毁交互物:{TargetEventName} id:{InstanceId}";
}
