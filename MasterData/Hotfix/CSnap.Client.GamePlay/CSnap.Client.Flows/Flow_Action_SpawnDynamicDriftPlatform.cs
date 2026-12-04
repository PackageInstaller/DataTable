using System.ComponentModel;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("投放动态移动平台", 0)]
[System.ComponentModel.Category("关卡Action/移动平台")]
public class Flow_Action_SpawnDynamicDriftPlatform : Flow_Action_Base
{
	[Header("DriftPlatformInstance表ID，-1为不指定")]
	public int InstanceId = -1;

	[Header("投放后自动运行")]
	public bool AutoActive = true;

	[Header("重新指定路点间运行时间, 大于0时生效")]
	public float TransCostTime = -1f;

	[Header("指定阵营，默认中立，用于携带的交互物")]
	public FlowEnum_SpawnInteractCampType Camp = FlowEnum_SpawnInteractCampType.Third;

	[Header("指定队伍ID，0为默认，不可为负数，用于携带的交互物")]
	public int TeamId;

	public override string name => $"投放移动平台:{TargetEventName}, InstanceId：{InstanceId}";
}
