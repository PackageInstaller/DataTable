using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity/移动")]
[Description("命令该单位向指定目标移动，基于镜头朝向，保持在镜头的固定位置，通常用在类似机器人跟随主角情况下")]
[Name("向指定目标移动，保持在相对位置", 0)]
[Icon("WheelchairMove", false, "")]
public class FixPosToEntity : ActionTask
{
	[Name("跟随目标Entity", 0)]
	public BBParameter<EntityWrap> targetEntity;

	[Name("向目标偏移", 0)]
	public BBParameter<Vector3> offset;

	[Name("初始速度", 0)]
	public BBParameter<float> initSpeed = 4f;

	[Name("加速度", 0)]
	public BBParameter<float> acceleration = 10f;

	[Name("最终速度", 0)]
	public BBParameter<float> targetSpeed = 10f;

	[Name("减速距离", 0)]
	public BBParameter<float> distance = 2f;

	public float precision = 0.1f;

	private float curSpeed;

	private bool isCatch;

	private Vector3[] posRecord = new Vector3[2];

	protected override void OnExecute()
	{
		curSpeed = initSpeed.value;
	}

	protected override void OnUpdate()
	{
		_ = Vector3.zero;
		Vector3 position = entity.GetEntity<AliveEntity>().data.transform.position;
		if (targetEntity.value.entity.GetEntity<AliveEntity>() == null)
		{
			return;
		}
		Vector3 position2 = targetEntity.value.entity.GetEntity<AliveEntity>().transform.position;
		if (posRecord.Length == 0)
		{
			posRecord[0] = position2;
		}
		else
		{
			posRecord[0] = posRecord[1];
			posRecord[1] = position2;
		}
		bool flag = entity.GetEntity<AliveEntity>().data.skillSyncInfo.skillState == ESkillStateType.None || entity.GetEntity<AliveEntity>().data.controlProperty.canMoveInSkilling;
		Transform transform = CameraManager.mainCamera.transform;
		Vector3 vector = position2 + transform.right * offset.value.x + new Vector3(0f, offset.value.y, 0f) + new Vector3(transform.forward.x, 0f, transform.forward.z) * offset.value.z - position;
		targetEntity.value.entity.GetEntity<AliveEntity>();
		float num = ((offset.value == Vector3.zero) ? targetEntity.value.entity.HitDistanceWith(entity) : vector.magnitude);
		if (posRecord.Length == 2 && Vector3.Distance(posRecord[0], posRecord[1]) <= float.Epsilon && num < 3f)
		{
			return;
		}
		if (precision > 0f && (num <= precision || num <= curSpeed * entity.GetEntity<AliveEntity>().deltaTimeFrame))
		{
			if (posRecord.Length == 2)
			{
				curSpeed = Vector3.Distance(posRecord[0], posRecord[1]) / entity.GetEntity<AliveEntity>().deltaTimeFrame;
			}
		}
		else
		{
			float value = acceleration.value;
			if (num <= distance.value)
			{
				curSpeed -= value * entity.GetEntity<AliveEntity>().deltaTimeFrame;
			}
			else
			{
				curSpeed += acceleration.value * entity.GetEntity<AliveEntity>().deltaTimeFrame;
			}
			if (value > 0f)
			{
				if (curSpeed > targetSpeed.value)
				{
					curSpeed = targetSpeed.value;
				}
			}
			else if (curSpeed < targetSpeed.value)
			{
				curSpeed = targetSpeed.value;
			}
		}
		if ((curSpeed > 0f) & flag)
		{
			Vector3 vector2 = vector.normalized * curSpeed;
			entity.GetEntity<AliveEntity>().transform.Translate(vector2 * entity.GetEntity<AliveEntity>().deltaTimeFrame, Space.World);
		}
		if (entity.GetEntity<AliveEntity>().data.skillSyncInfo.skillState == ESkillStateType.None && targetEntity.value.entity.GetEntity<AliveEntity>().data.lockTarget == null)
		{
			string text = entity.GetEntity<AliveEntity>().data.animator.GetCurrentAnimatorStateInfo(0).name;
			if (curSpeed > 0f)
			{
				if (!entity.GetEntity<AliveEntity>().data.animator.blackBoard.isBattle && entity.GetEntity<AliveEntity>().data.animator.hasRunWorld)
				{
					if (text != "Run_World")
					{
						entity.GetEntity<AliveEntity>().data.animator.CrossFade("Run_World");
					}
				}
				else if (text != "Run")
				{
					entity.GetEntity<AliveEntity>().data.animator.CrossFade("Run");
				}
			}
			entity.GetEntity<AliveEntity>().data.animator.SetFloat(AnimParamHash.SpeedRate, curSpeed / targetSpeed.value);
		}
		if (entity.GetEntity<AliveEntity>().data.skillSyncInfo.skillState == ESkillStateType.None && targetEntity.value.entity.GetEntity<AliveEntity>().data.lockTarget == null)
		{
			Quaternion b = Quaternion.LookRotation(targetEntity.value.entity.GetEntity<AliveEntity>().transform.forward);
			Quaternion rotation = Quaternion.Slerp(entity.GetEntity<AliveEntity>().transform.rotation, b, 1f - Mathf.Exp(-10f * entity.GetEntity<AliveEntity>().deltaTimeFrame * curSpeed / targetSpeed.value));
			entity.GetEntity<AliveEntity>().transform.rotation = rotation;
		}
	}

	protected override void OnStop()
	{
	}
}
