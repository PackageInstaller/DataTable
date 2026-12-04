using CSnap.Core;
using CSnap.Framework.PrefabPool;
using CSnap.Gameplay;
using Entitas;
using UnityEngine;

namespace CustomGamePlay;

[TimelineEvent(ELogicTimelineEventType.CameraPrefabAnimationDurationEvent, typeof(LogicTimelineCameraPrefabAnimationTrack), 20)]
public class TimelineCameraPrefabAnimationEvent : LogicTimelineDurationEventBase
{
	public string prefabName;

	private Animation animation;

	private GameObject animationObj;

	protected override void OnInit(World world, LogicTimelineDurationEventArgs durationEventArgs)
	{
	}

	protected override LogicTimelineDurationEventBase? OnCopyLogicTimelineEventBase()
	{
		TimelineCameraPrefabAnimationEvent oneObject = CommonObjectPool.Instance().GetOneObject<TimelineCameraPrefabAnimationEvent>();
		oneObject.prefabName = prefabName;
		return oneObject;
	}

	protected override void OnTrigger(float curFrameIndex)
	{
		Entity entity = OwnerWorld.GetEntity(OwnerEntityID);
		if (entity == null || !entity.IsAutonomousEntity(OwnerWorld))
		{
			return;
		}
		PoolService poolService = OwnerWorld?.GetService<IService>("NewPoolService") as PoolService;
		animationObj = poolService.GetDefault().Spawn(prefabName, null).GetGameObject();
		if ((object)animationObj == null)
		{
			return;
		}
		animation = animationObj.GetComponent<Animation>();
		if ((object)animation != null)
		{
			Entity cameraEntity = CameraUtil.GetCameraEntity(OwnerWorld);
			if (cameraEntity != null && cameraEntity.GetEntityActor<EntityActor>() is ICameraAbilityHandler cameraAbilityHandler)
			{
				cameraAbilityHandler.AttachPrefabToCamera(animationObj);
				animation.Play();
			}
		}
	}

	protected override void OnFinish()
	{
		if (animation != null)
		{
			animation.Stop();
		}
		animation = null;
		if (animationObj != null)
		{
			(OwnerWorld.GetService<IService>("NewPoolService") as PoolService).GetDefault().Release(animationObj);
		}
		animationObj = null;
	}

	public override void OnReset()
	{
		base.OnReset();
		prefabName = string.Empty;
		animation = null;
		if (animationObj != null)
		{
			(OwnerWorld.GetService<IService>("NewPoolService") as PoolService).GetDefault().Release(animationObj);
		}
		animationObj = null;
	}
}
