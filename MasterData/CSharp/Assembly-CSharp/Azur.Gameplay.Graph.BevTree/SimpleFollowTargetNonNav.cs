using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Name("跟随移动目标(无Navmesh版)", 0)]
[Description("简易版,无NewNavMeshAgent跟随物体")]
public class SimpleFollowTargetNonNav : EntityUpdateBaseAction
{
	[Name("跟随目标Entity", 0)]
	public BBParameter<EntityWrap> targetEntity;

	[Name("最大移动速度", 0)]
	public BBParameter<float> maxSpeed;

	[Name("加速度", 0)]
	public BBParameter<float> aSpeed;

	[Name("负加速度", 0)]
	public BBParameter<float> dSpeed;

	[Name("检测到达目标点的阈值", 0)]
	public float precision = 1f;

	[Name("水灵之间间隔", 0)]
	public float gap = 0.3f;

	[Name("第几个跟随水滴", 0)]
	public BBParameter<float> index = 0f;

	private float moveSpeed;

	protected override EStartStatus OnStart()
	{
		if (targetEntity.value.entity == null || targetEntity.value.entity.entity.transform == null)
		{
			return EStartStatus.Failure;
		}
		return EStartStatus.Running;
	}

	protected override bool OnPlay()
	{
		if (targetEntity.value.entity == null || targetEntity.value.entity.entity.transform == null)
		{
			OnEndPlay();
			return true;
		}
		Vector3 position = targetEntity.value.entity.entity.transform.position;
		Vector3 position2 = entity.GetEntity<AliveEntity>().transform.position;
		Vector3 normalized = (position - position2).normalized;
		entity.GetEntity<AliveEntity>().data.SetPosition(position2 + entity.GetEntity<AliveEntity>().deltaTime * moveSpeed * normalized);
		float num = precision + index.value * gap;
		if (Vector3.Distance(position2, position) > num)
		{
			moveSpeed = Mathf.Min(moveSpeed + aSpeed.value * entity.GetEntity<AliveEntity>().deltaTime, maxSpeed.value);
			entity.GetEntity<AliveEntity>().model.transform.LookAt(new Vector3(position.x, entity.GetEntity<AliveEntity>().transform.position.y, position.z));
		}
		else if (Vector3.Distance(position2, position) > num / 2f)
		{
			moveSpeed = Mathf.Max(moveSpeed - dSpeed.value * entity.GetEntity<AliveEntity>().deltaTime, 0.1f);
			entity.GetEntity<AliveEntity>().model.transform.LookAt(new Vector3(position.x, entity.GetEntity<AliveEntity>().transform.position.y, position.z));
		}
		else
		{
			moveSpeed = 0f;
		}
		OnEndPlay();
		return true;
	}

	protected override void OnEnd(bool interrupted)
	{
		if (interrupted)
		{
			moveSpeed = 0f;
		}
	}
}
