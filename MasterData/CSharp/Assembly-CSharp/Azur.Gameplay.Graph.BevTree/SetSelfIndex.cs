using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Name("根据entity id设置自己的索引", 0)]
[Description("设置索引")]
public class SetSelfIndex : CommonOneBaseAction
{
	[BlackboardOnly]
	public BBParameter<List<int>> entityIdList;

	[BlackboardOnly]
	public BBParameter<List<Vector3>> posList;

	[BlackboardOnly]
	public BBParameter<int> indexParam;

	[BlackboardOnly]
	public BBParameter<Vector3> posParam;

	[BlackboardOnly]
	public BBParameter<int> entityIdParam;

	protected override bool OnPlay()
	{
		if (entityIdList == null || entityIdList.value == null || posList == null || posList.value == null)
		{
			return false;
		}
		int entityId = entity.GetEntity<AliveEntity>().data.entityId;
		int num = entityIdList.value.IndexOf(entityId);
		indexParam.value = num;
		posParam.value = posList.value.SafeGetDataSlient(num);
		entityIdParam.value = entityId;
		return true;
	}
}
