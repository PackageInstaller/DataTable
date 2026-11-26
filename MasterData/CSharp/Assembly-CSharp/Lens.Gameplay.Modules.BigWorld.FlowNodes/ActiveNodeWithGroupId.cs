using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Name("激活战场节点组", 0)]
[Category("Functions/战斗流程逻辑/激活战场节点组")]
[Description("激活战场中的指定ID组的节点")]
public class ActiveNodeWithGroupId : FlowNode
{
	private FlowInput _in;

	private FlowOutput _out;

	private ValueInput<int> _GroupId;

	public override string name => $"激活战场第{_GroupId.value}节点组";

	protected override void RegisterPorts()
	{
		_in = AddFlowInput("In", OnCast);
		_out = AddFlowOutput("out");
		_GroupId = AddValueInput<int>("ID组", "GroupId");
	}

	private void OnCast(Flow f)
	{
		CommonIntEventArgs e = ClassManager.Get<CommonIntEventArgs>();
		e.intArg = _GroupId.value;
		ExternalManager.DispatchEvent(EExternalEventType.ActiveNodeWithGroupId, e);
		e.Free();
		_out.Call(f);
	}

	[ContextMenu("关联文档")]
	public void URL()
	{
		Application.OpenURL("https://ooia5293gn.feishu.cn/wiki/QQpNwXTgEiArM6kvq3YcgQClnKd");
	}
}
