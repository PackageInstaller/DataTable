using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("获取世界怪物组", 0)]
[Category("世界/通用/怪物组")]
[Description("获取世界怪物组")]
public class GetWorldEnemyGroup : WorldFlowNode
{
	[GatherPortsCallback]
	[Name("怪物组ID[MapId]", 0)]
	public BBParameter<int> m_worldMapId;

	protected override void RegisterPorts()
	{
		AddValueOutput("World Enemy", GetWorldEnemy);
		AddValueOutput("Enemy Group", GetEnemyGroup);
	}

	private WorldEnemyGroup GetWorldEnemy()
	{
		return AzurWorld.WorldMapMgr.GetWorldMapUnit<WorldEnemyGroup>(m_worldMapId.value);
	}

	private EnemyGroupUnit GetEnemyGroup()
	{
		return GetWorldEnemy()?.Group;
	}
}
