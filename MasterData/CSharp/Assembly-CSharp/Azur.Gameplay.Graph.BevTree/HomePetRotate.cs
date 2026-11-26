using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Name("家园宠物旋转", 0)]
[Description("家园宠物旋转")]
public class HomePetRotate : HomeUpdateBaseAction
{
	[Name("旋转速度", 0)]
	public BBParameter<float> rotateSpeed;

	[Name("旋转目标值", 0)]
	public BBParameter<Vector3> rotateTo;

	[Name("位置差值到目标值", 0)]
	public BBParameter<Vector3> setToTargetPos;

	protected override string info => "家园宠物旋转";

	public HomePetRotate()
	{
		maxWaitTime = 5f;
	}

	protected override bool OnPlay()
	{
		if (entity == null)
		{
			return false;
		}
		AliveEntity aliveEntity = entity.GetEntity<AliveEntity>();
		Quaternion rotation = aliveEntity.transform.rotation;
		Quaternion quaternion = Quaternion.Euler(rotateTo.value);
		bool flag = Mathf.Abs(Quaternion.Angle(rotation, quaternion)) < 0.5f;
		if (flag)
		{
			aliveEntity.transform.rotation = quaternion;
		}
		else
		{
			aliveEntity.transform.rotation = Quaternion.RotateTowards(rotation, quaternion, rotateSpeed.value * Time.deltaTime);
		}
		bool flag2 = true;
		if (!setToTargetPos.isNoneOrNull)
		{
			Vector3 position = aliveEntity.transform.position;
			Vector3 value = setToTargetPos.value;
			Vector3 vector = value - position;
			vector.y = 0f;
			if (vector.sqrMagnitude > 0.0025000002f)
			{
				aliveEntity.SafeSetPosition(Vector3.MoveTowards(position, value, rotateSpeed.value * Time.deltaTime));
				flag2 = false;
			}
		}
		if (flag & flag2)
		{
			OnEndPlay();
		}
		return true;
	}
}
