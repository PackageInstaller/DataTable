using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("FBFF88")]
[Name("获取怪物组内的配置怪物数量", 0)]
[Category("世界/通用/怪物组")]
[Description("根据worldMap id获取怪物组配置的怪物数量")]
public class GetGroupEnemyCount : WorldFlowNode
{
	[GatherPortsCallback]
	[Name("怪物组ID[MapId]", 0)]
	public BBParameter<int> m_worldMapId;

	protected override void RegisterPorts()
	{
	}
}
