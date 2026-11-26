using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Description("获取的坐标点存在Blackboard属性中")]
[Name("目前前方点", 0)]
public class GetPlayerForwardPos : CommonOneBaseAction
{
	[Name("距离", 0)]
	public float dis = 10f;

	[Name("偏移角度", 0)]
	public float angle;

	[Name("选取结果", 0)]
	[BlackboardOnly]
	[RequiredField]
	public new BBParameter<EntityWrap> entity;

	[Name("坐标值", 0)]
	[BlackboardOnly]
	[RequiredField]
	public BBParameter<Vector3> result;

	protected override string info => $"保存至[{result}]";

	protected override bool OnPlay()
	{
		EntityHandle entityHandle = entity.value.entity;
		if (entityHandle != null)
		{
			Vector3 forward = entityHandle.entity.transform.forward;
			Vector3 vector = entityHandle.entity.transform.position + forward.normalized * dis;
			if (angle != 0f)
			{
				vector = Quaternion.AngleAxis(angle, Vector3.up) * vector;
			}
			result.value = vector;
		}
		return true;
	}
}
