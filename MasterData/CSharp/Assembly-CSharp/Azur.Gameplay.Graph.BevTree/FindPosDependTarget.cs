using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Name("根据目标寻找随机坐标", 0)]
[Description("根据目标寻找随机坐标")]
public class FindPosDependTarget : CommonOneBaseAction
{
	[Name("类型", 0)]
	public EFindPosDependTargetType findPosType;

	[Name("目标entityA", 0)]
	public BBParameter<EntityWrap> targetEntityA;

	[Name("目标entityB", 0)]
	public BBParameter<EntityWrap> targetEntityB;

	[Name("选取半径", 0)]
	public BBParameter<float> range;

	[Name("最小选取半径", 0)]
	public BBParameter<float> minRange = 0f;

	[Name("选取角度", 0)]
	public BBParameter<float> angle;

	[Name("选取结果", 0)]
	[BlackboardOnly]
	[RequiredField]
	public BBParameter<Vector3> result;

	protected override bool OnPlay()
	{
		Entity entity = targetEntityA.value.entity.entity;
		Entity entity2 = targetEntityB.value.entity.entity;
		Vector3 value = Vector3.zero;
		if (findPosType == EFindPosDependTargetType.EscapeFromTarget && entity != null && entity2 != null)
		{
			Vector3 position = entity.transform.position;
			Vector3 position2 = entity2.transform.position;
			Vector3 normalized = (position - position2).normalized;
			Vector3 vector = Quaternion.AngleAxis(Random.Range((0f - angle.value) / 2f, angle.value / 2f), Vector3.up) * normalized;
			float num = Random.Range(Mathf.Clamp((minRange != null) ? minRange.value : 0f, 0f, range.value), range.value);
			value = position + vector * num;
		}
		result.value = value;
		return true;
	}
}
