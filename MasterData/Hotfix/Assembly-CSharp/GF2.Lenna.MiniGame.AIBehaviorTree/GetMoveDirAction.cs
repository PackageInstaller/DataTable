using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace GF2.Lenna.MiniGame.AIBehaviorTree;

[TaskCategory("MiniShootOnly")]
public class GetMoveDirAction : MiniAction
{
	public SharedVector3 target;

	public SharedVector2 dir;

	public override TaskStatus OnUpdate()
	{
		UnityEngine.Vector2 vector = new UnityEngine.Vector2(target.Value.x - transform.position.x, target.Value.y - transform.position.y);
		dir.SetValue(vector);
		return TaskStatus.Success;
	}
}
