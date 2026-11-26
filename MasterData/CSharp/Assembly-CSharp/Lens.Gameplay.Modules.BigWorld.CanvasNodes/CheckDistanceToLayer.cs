using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Name("与目标层的距离检测", 0)]
[Category("Entity/距离检测")]
public class CheckDistanceToLayer : ConditionTask
{
	[BlackboardOnly]
	public BBParameter<EntityWrap> checkTarget;

	[RequiredField]
	public LayerMask checkTargetLayer;

	public BBParameter<float> distance = 3f;

	[Name("得出的角度", 0)]
	public BBParameter<float> angle = 0f;

	private Vector3[] directions = new Vector3[8];

	private int lastCheckFrame = -1;

	private bool lastCheckResult;

	protected override string info => $"8射线感知 {distance.value}m 内的 {checkTargetLayer.ToString()}";

	protected override bool OnCheck()
	{
		bool result = false;
		if (!(checkTarget.value.entity?.entity is AliveEntity aliveEntity))
		{
			return false;
		}
		if (Time.frameCount != lastCheckFrame + 1)
		{
			RelativeTransform transform = aliveEntity.transform;
			Vector3 worldPosition = transform.worldPosition;
			float num = float.MaxValue;
			Vector3 vector = Vector3.zero;
			bool flag = false;
			Vector3 forward = transform.forward;
			Vector3 right = transform.right;
			directions[0] = forward;
			directions[1] = right;
			directions[2] = -forward;
			directions[3] = -right;
			directions[4] = Quaternion.AngleAxis(45f, Vector3.up) * forward;
			directions[5] = Quaternion.AngleAxis(-45f, Vector3.up) * forward;
			directions[6] = Quaternion.AngleAxis(135f, Vector3.up) * forward;
			directions[7] = Quaternion.AngleAxis(-135f, Vector3.up) * forward;
			Vector3[] array = directions;
			foreach (Vector3 direction in array)
			{
				if (Physics.Raycast(worldPosition, direction, out var hitInfo, distance.value, checkTargetLayer.value))
				{
					float num2 = hitInfo.distance;
					if (num2 < num)
					{
						num = num2;
						vector = hitInfo.point;
						flag = true;
					}
				}
			}
			if (flag)
			{
				Vector3 to = vector - worldPosition;
				if (to.sqrMagnitude > 0.001f)
				{
					angle.value = Vector3.SignedAngle(forward, to, Vector3.up);
				}
				result = true;
			}
			lastCheckResult = result;
			lastCheckFrame = Time.frameCount;
			return result;
		}
		return lastCheckResult;
	}
}
