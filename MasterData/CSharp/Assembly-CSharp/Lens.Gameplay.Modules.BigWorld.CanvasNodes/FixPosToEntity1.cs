using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity/移动")]
[Description("命令该单位向指定目标移动，基于镜头朝向，保持在镜头的固定位置，通常用在类似机器人跟随主角情况下")]
[Name("向指定目标移动，保持在相对位置1", 0)]
[Icon("WheelchairMove", false, "")]
public class FixPosToEntity1 : ActionTask
{
	[Name("跟随目标Entity", 0)]
	public BBParameter<EntityWrap> targetEntity;

	[Name("向目标偏移", 0)]
	public BBParameter<Vector3> offset;

	[Name("最小平滑时间", 0)]
	public float minSmoothTime = 0.1f;

	[Name("最大平滑时间", 0)]
	public float maxSmoothTime = 0.3f;

	[Name("旋转速度", 0)]
	public float rotateSpeed = 10f;

	public float precision = 0.1f;

	private Vector3[] posRecord = new Vector3[2];

	private float realSpeed = 6f;

	private Vector3 currentVelocity = Vector3.zero;

	protected override void OnExecute()
	{
		if (entity.GetEntity<AliveEntity>().data.aliveProperty.runBattleSpeed == -1f)
		{
			if (!entity.GetEntity<AliveEntity>().data.animator.blackBoard.isBattle && entity.GetEntity<AliveEntity>().data.animator.hasRunWorld)
			{
				realSpeed = entity.GetEntity<AliveEntity>().GetStateRootMotionSpeed("Run_World", entity.GetEntity<AliveEntity>().data.unitConfig.modelScale.get_Item(0));
			}
			else
			{
				realSpeed = entity.GetEntity<AliveEntity>().GetStateRootMotionSpeed("Run", entity.GetEntity<AliveEntity>().data.unitConfig.modelScale.get_Item(0));
			}
			realSpeed = entity.GetEntity<AliveEntity>().GetTheoreticalSpeedNoScale(realSpeed, entity.GetEntity<AliveEntity>().data.aliveProperty.SpeedReviseRatio);
		}
		else
		{
			realSpeed = entity.GetEntity<AliveEntity>().GetTheoreticalSpeed(entity.GetEntity<AliveEntity>().data.aliveProperty.runBattleSpeed, entity.GetEntity<AliveEntity>().data.aliveProperty.SpeedReviseRatio, entity.GetEntity<AliveEntity>().data.unitConfig.modelScale.get_Item(0));
		}
	}

	protected override void OnUpdate()
	{
		_ = Vector3.zero;
		_ = entity.GetEntity<AliveEntity>().data.transform.position;
		if (targetEntity.value.entity.GetEntity<AliveEntity>() == null)
		{
			return;
		}
		Vector3 position = targetEntity.value.entity.GetEntity<AliveEntity>().transform.position;
		if (posRecord.Length == 0)
		{
			posRecord[0] = position;
		}
		else
		{
			posRecord[0] = posRecord[1];
			posRecord[1] = position;
		}
		bool num = entity.GetEntity<AliveEntity>().data.skillSyncInfo.skillState == ESkillStateType.None || entity.GetEntity<AliveEntity>().data.controlProperty.canMoveInSkilling;
		_ = CameraManager.mainCamera.transform;
		float num2 = 0f;
		if (posRecord.Length == 2 && targetEntity.value.entity.GetEntity<AliveEntity>().deltaTimeFrame != 0f)
		{
			num2 = Vector3.Distance(posRecord[0], posRecord[1]) / targetEntity.value.entity.GetEntity<AliveEntity>().deltaTimeFrame;
		}
		float smoothTime = Mathf.Lerp(maxSmoothTime, minSmoothTime, num2 / realSpeed);
		Vector3 vector = position + targetEntity.value.entity.GetEntity<AliveEntity>().transform.TransformDirection(offset.value);
		vector = CameraManager.mainCamera.ViewportToWorldPoint(offset.value);
		if (num && num2 > 0f)
		{
			entity.GetEntity<AliveEntity>().transform.position = Vector3.SmoothDamp(entity.GetEntity<AliveEntity>().transform.position, vector, ref currentVelocity, smoothTime);
		}
		if (entity.GetEntity<AliveEntity>().data.skillSyncInfo.skillState == ESkillStateType.None && targetEntity.value.entity.GetEntity<AliveEntity>().data.lockTarget == null)
		{
			string text = entity.GetEntity<AliveEntity>().data.animator.GetCurrentAnimatorStateInfo(0).name;
			if (currentVelocity.magnitude > 0f)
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
			entity.GetEntity<AliveEntity>().data.animator.SetFloat(AnimParamHash.SpeedRate, currentVelocity.magnitude / realSpeed);
		}
		if (entity.GetEntity<AliveEntity>().data.skillSyncInfo.skillState == ESkillStateType.None && targetEntity.value.entity.GetEntity<AliveEntity>().data.lockTarget == null)
		{
			Quaternion b = Quaternion.LookRotation(targetEntity.value.entity.GetEntity<AliveEntity>().transform.forward);
			Quaternion rotation = Quaternion.Slerp(entity.GetEntity<AliveEntity>().transform.rotation, b, 1f - Mathf.Exp((0f - rotateSpeed) * entity.GetEntity<AliveEntity>().deltaTimeFrame * currentVelocity.magnitude / realSpeed));
			entity.GetEntity<AliveEntity>().transform.rotation = rotation;
		}
	}

	protected override void OnStop()
	{
	}
}
