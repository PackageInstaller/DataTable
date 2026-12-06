using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using FireLineOut.Logic;
using UnityEngine;

namespace GF2.Lenna.MiniGame.AIBehaviorTree;

[TaskCategory("MiniShootOnly")]
public class MiniWait : MiniAction
{
	[BehaviorDesigner.Runtime.Tasks.Tooltip("The amount of time to wait")]
	public SharedFloat waitTime = 1f;

	[BehaviorDesigner.Runtime.Tasks.Tooltip("Should the wait be randomized?")]
	public SharedBool randomWait = false;

	[BehaviorDesigner.Runtime.Tasks.Tooltip("The minimum wait time if random wait is enabled")]
	public SharedFloat randomWaitMin = 1f;

	[BehaviorDesigner.Runtime.Tasks.Tooltip("The maximum wait time if random wait is enabled")]
	public SharedFloat randomWaitMax = 1f;

	private float waitDuration;

	private float startTime;

	private float pauseTime;

	private MonsterBaseNew monsterBase;

	public override void OnStart()
	{
		base.OnStart();
		startTime = Time.time;
		if (randomWait.Value)
		{
			waitDuration = Random.Range(randomWaitMin.Value, randomWaitMax.Value);
		}
		else
		{
			waitDuration = waitTime.Value;
		}
		monsterBase = transform.GetComponent<MonsterBaseNew>();
	}

	public override TaskStatus OnUpdate()
	{
		if (monsterBase.rigidbody != null)
		{
			monsterBase.rigidbody.velocity = Vector3.zero;
		}
		if (startTime + waitDuration < Time.time)
		{
			return TaskStatus.Success;
		}
		return TaskStatus.Running;
	}

	public override void OnPause(bool paused)
	{
		if (paused)
		{
			pauseTime = Time.time;
		}
		else
		{
			startTime += Time.time - pauseTime;
		}
	}

	public override void OnReset()
	{
		waitTime = 1f;
		randomWait = false;
		randomWaitMin = 1f;
		randomWaitMax = 1f;
	}
}
