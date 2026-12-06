using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using FireLineOut.Logic;
using UnityEngine;

namespace GF2.Lenna.MiniGame.AIBehaviorTree;

[TaskCategory("MiniShootOnly")]
public class MonsterMoveAction : MiniAction
{
	public SharedFloat upTime;

	public SharedFloat downTime;

	public SharedFloat aSpeed;

	public SharedFloat dSpeed;

	public SharedVector2 dir;

	private UnityEngine.Vector2 velocity;

	private bool vPlus = true;

	private float time0;

	private float time1;

	private TaskStatus nowStatus;

	private MonsterBaseNew monsterBase;

	public override void OnStart()
	{
		base.OnStart();
		vPlus = true;
		time0 = upTime.Value;
		time1 = downTime.Value;
		velocity = UnityEngine.Vector2.zero;
		nowStatus = TaskStatus.Running;
	}

	public override void OnFixedUpdate()
	{
		base.OnFixedUpdate();
		if (monsterBase == null)
		{
			monsterBase = transform.GetComponent<MonsterBaseNew>();
		}
		monsterBase?.CEIAKCDMDNP();
		if (time0 > 0f)
		{
			velocity += ((UnityEngine.Vector2)dir.GetValue()).normalized * aSpeed.Value;
			time0 -= Time.fixedDeltaTime;
		}
		else
		{
			if (!(time1 > 0f))
			{
				transform.GetComponent<MonsterBaseNew>()?.BPINCAJNIOC();
				nowStatus = TaskStatus.Success;
				return;
			}
			time1 -= Time.fixedDeltaTime;
			velocity -= ((UnityEngine.Vector2)dir.GetValue()).normalized * dSpeed.Value;
		}
		transform.position += new Vector3(velocity.x, velocity.y, 0f);
		nowStatus = TaskStatus.Running;
	}

	public override TaskStatus OnUpdate()
	{
		return nowStatus;
	}
}
