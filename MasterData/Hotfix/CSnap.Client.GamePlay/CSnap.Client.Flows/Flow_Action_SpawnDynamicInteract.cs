using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("投放动态交互物", 0)]
[Category("服务端/关卡/关卡Action/交互物")]
public class Flow_Action_SpawnDynamicInteract : Flow_Action_Base
{
	[Header("InteractInstance表ID， -1为不指定")]
	public int InstanceId = -1;

	[Header("图销毁时自动移除")]
	public bool AutoDespawn = true;

	[Header("指定阵营，默认中立")]
	public FlowEnum_SpawnInteractCampType Camp = FlowEnum_SpawnInteractCampType.Third;

	[Header("指定队伍ID，0为默认，负数哒咩")]
	public int TeamId;

	[Header("强制更换ID，大于0时生效")]
	public int ForceSetInstanceId = -1;

	public override string name => $"投放动态交互物:{TargetEventName}id:{InstanceId}";
}
