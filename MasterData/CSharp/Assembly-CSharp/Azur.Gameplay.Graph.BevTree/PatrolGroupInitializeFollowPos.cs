using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Name("初始化巡逻组跟随点", 0)]
[Description("初始化巡逻组跟随点")]
public class PatrolGroupInitializeFollowPos : PatrolOneBaseAction
{
	[BlackboardOnly]
	[Name("跟随点路径列表 (Out)", 0)]
	public BBParameter<List<Vector3>> pathPosList;

	[Name("路径起始编号", 0)]
	public BBParameter<int> pathPosNo;

	[BlackboardOnly]
	[Name("巡逻是否结束", 0)]
	public BBParameter<bool> isPatrolEnd;

	protected override string info => $"初始化巡逻组跟随点 [{pathPosList}]";

	protected override bool OnPlay()
	{
		if (pathPosList.value == null)
		{
			pathPosList.value = new List<Vector3>();
		}
		if (entity.entity is MonsterEntity monsterEntity && monsterEntity != null)
		{
			GroupMoveManager.GetPosListToStart(monsterEntity.BindHandle, pathPosList.value);
			pathPosNo.value = 0;
			isPatrolEnd.value = false;
			return true;
		}
		return false;
	}
}
