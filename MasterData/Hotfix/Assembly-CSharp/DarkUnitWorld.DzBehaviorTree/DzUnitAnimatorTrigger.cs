using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using LogEngine;
using UnityEngine;

namespace DarkUnitWorld.DzBehaviorTree;

[TaskCategory("DzGameOnly")]
[TaskDescription("播放动画 等待特定时间后返回成功")]
public class DzUnitAnimatorTrigger : DzBTActionBase
{
	[BehaviorDesigner.Runtime.Tasks.Tooltip("等待时间 秒")]
	public SharedFloat waitTime = 1f;

	[BehaviorDesigner.Runtime.Tasks.Tooltip("是否启用随机")]
	public SharedBool randomWait = false;

	[BehaviorDesigner.Runtime.Tasks.Tooltip("当启用随机最小随机时间 单位:秒")]
	public SharedFloat randomWaitMin = 1f;

	[BehaviorDesigner.Runtime.Tasks.Tooltip("当启用随机最大随机时间 单位:秒")]
	public SharedFloat randomWaitMax = 1f;

	[BehaviorDesigner.Runtime.Tasks.Tooltip("动画的Trigger名称")]
	public SharedString AnimatorTrigger = string.Empty;

	private float waitDuration;

	private float startTime;

	private float pauseTime;

	public override void OnStart()
	{
		startTime = Time.time;
		if (randomWait.Value)
		{
			waitDuration = Random.Range(randomWaitMin.Value, randomWaitMax.Value);
		}
		else
		{
			waitDuration = waitTime.Value;
		}
		string value = AnimatorTrigger.Value;
		if (string.IsNullOrEmpty(value))
		{
			LoggerHelper.Error("DzUnitAnimatorTrigger 触发动画名称为 null");
		}
		else
		{
			dzUnitBridge?.ExecuteAnimatorEvent(value);
		}
	}

	public override TaskStatus OnUpdate()
	{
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
