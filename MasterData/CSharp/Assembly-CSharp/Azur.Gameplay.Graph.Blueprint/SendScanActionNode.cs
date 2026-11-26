using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("设置扫描标记", 0)]
[Category("世界/通用")]
[Description("通知扫描entity被交互")]
public class SendScanActionNode : WorldFlowNode
{
	protected override void RegisterPorts()
	{
		FlowOutput o = AddFlowOutput("Out");
		AddFlowInput("In", (Flow f) =>
		{
			if (entity == null || entity.entity.data == null)
			{
				o.Call(f);
			}
			else
			{
				AzurWorld.ScanMgr.ScanAction(entity.entity.data.entityId);
			}
		});
	}
}
