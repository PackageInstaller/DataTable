using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Name("找到指定对象的位置", 0)]
[Description("简易版，使用NewNavMeshAgent进行移动")]
public class FindWorldMapPos : EntityOneBaseAction
{
	[BlackboardOnly]
	[Name("目标world_map_id", 0)]
	public BBParameter<int> tarId;

	[Name("目标world_map_id", 0)]
	public BBParameter<EWorldObjectType> objType;

	[BlackboardOnly]
	[Name("黑板值的key", 0)]
	public BBParameter<string> posKey;

	protected override bool OnPlay()
	{
		EntityHandle entityHandle = AzurWorld.WorldMapMgr.TryGetEntity(tarId.GetValue());
		if (entityHandle == null)
		{
			return false;
		}
		Vector3 position = entityHandle.entity.transform.position;
		blackboard.SetVariableValue(posKey.name, position);
		return true;
	}
}
