using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Name("获取奇波跟随目标点", 0)]
[Description("如果不处理失败，则默认前提是必须已经进入了跟随点阵")]
public class GetKiboFollowPoint : EntityOneBaseAction
{
	[Name("飞行奇波使用当前高度点位", 0)]
	[Tooltip("1 - 飞行奇波取点时高度为当前高度；0 - 采用默认的以玩家侧的高度为基准")]
	public BBParameter<int> flyingKiboUseCurHeight = 1;

	[Name("高度偏移", 0)]
	[ShowIf("maybeFlyingKiboUseCurHeight", 0, false)]
	public BBParameter<float> yOffset = 0f;

	[Name("获取目标点结果", 0)]
	[BlackboardOnly]
	[RequiredField]
	public BBParameter<Vector3> result;

	protected override string info => $"获取奇波跟随点保存至[{result}]";

	protected override bool OnPlay()
	{
		AliveEntity aliveEntity = entity?.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			return false;
		}
		if (!AzurWorld.kiboFollowManager.GetKiboFollowPos(aliveEntity.data.entityId, out var pos))
		{
			return false;
		}
		if (flyingKiboUseCurHeight.value > 0 && aliveEntity.IsAirMove())
		{
			pos.y = aliveEntity.transform.position.y;
		}
		else
		{
			pos.y += yOffset.value;
		}
		result.value = pos;
		return true;
	}
}
