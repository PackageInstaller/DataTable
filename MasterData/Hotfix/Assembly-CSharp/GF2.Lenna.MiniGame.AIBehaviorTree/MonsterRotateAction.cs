using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace GF2.Lenna.MiniGame.AIBehaviorTree;

[TaskCategory("MiniShootOnly")]
public class MonsterRotateAction : MiniAction
{
	public SharedVector2 dir;

	public override TaskStatus OnUpdate()
	{
		float num = UnityEngine.Vector2.Angle(Vector3.right, (UnityEngine.Vector2)dir.GetValue());
		if (Vector3.Cross(Vector3.right, (UnityEngine.Vector2)dir.GetValue()).z < 0f)
		{
			num = 360f - num;
		}
		if (transform.localScale.x == 1f)
		{
			num += 180f;
		}
		transform.rotation = Quaternion.AngleAxis(num, Vector3.forward) * transform.rotation;
		return TaskStatus.Success;
	}
}
