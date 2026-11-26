using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.CulTrial;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("养成试炼通过tags创建worldMap", 0)]
[Category("世界/养成试炼")]
[Description("养成试炼通过tags筛选创建的worldMap")]
public class CulTrialCreateWorldMapByTags : WorldFlowNode
{
	protected override void RegisterPorts()
	{
		FlowOutput o = AddFlowOutput("Out");
		ValueInput<List<int>> tags = AddValueInput<List<int>>("筛选标签列表");
		ValueInput<int> totalWaveCount = AddValueInput<int>("总波数");
		AddFlowInput("In", (Flow f) =>
		{
			status = Status.Running;
			if (tags != null && tags.value != null && tags.value.Count > 0)
			{
				AzurWorld.culTrialMgr.DispatchEvent(ECulTrialEvent.CulTrialCreateWorldMapByTags, VarList.Get() < tags.value < totalWaveCount.value);
				status = Status.Success;
				o.Call(f);
			}
			else
			{
				status = Status.Failure;
				o.Call(f);
			}
		});
	}
}
