using CSnap.Gameplay;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class PlayableBehavior_Camera : PlayableBehaviorBase
{
	public const string CameraAnimsName = "SO_Anim_Camera";

	protected SO_Anim_Common CameraAnims;

	private CameraAnimSpawnParam animSpawnParam;

	public PlayableAsset_Camera_Params param;

	private Transform cachedTimelineCamera;

	private Transform cachedAnimationRoot;

	private Transform cachedAnimationRootParent;

	private CameraSpawnParam spawnParam;

	public const string AnimationRootTag = "CameraAnimationRoot";

	protected override void OnTrigger()
	{
		base.OnTrigger();
		CameraAnims = AssetFacade4Battle.LoadAsset<SO_Anim_Common>("SO_Anim_Camera");
		animSpawnParam = new CameraAnimSpawnParam
		{
			animationClipName = param.animationClipName,
			useCurrentPosition = param.useCurrentPosition,
			useCurrentRotation = param.useCurrentRotation,
			position = param.position,
			rotationEuler = param.rotationEuler
		};
		if (param.monsterInstanceId != 0 && !string.IsNullOrEmpty(param.eventName))
		{
			Entity entity = TryGetMonsterEntity(param.monsterInstanceId, param.eventName);
			if (entity == null)
			{
				return;
			}
			if (string.IsNullOrEmpty(param.socketName))
			{
				param.socketName = "Root";
			}
			Transform attachedTransform = _World.GetEntityActor<EntityActor>(entity).FindLogicSocketWithInheritor<MonsterAvatarLoaderLogicSocket>()?.FindTransformFromAvatarMesh(param.socketName, 1);
			animSpawnParam.attachedTransform = attachedTransform;
		}
		spawnParam = new CameraSpawnParam
		{
			priority = param.priority,
			cameraPrefabName = ((!string.IsNullOrEmpty(param.cameraPrefabName)) ? param.cameraPrefabName : "CameraCfg_FollowAnimCamera")
		};
		bool useCurrentPosition = true;
		bool useCurrentRotation = true;
		cachedTimelineCamera = CameraUtil.CreateTimelineCamera(_World, spawnParam, null, useCurrentPosition, useCurrentRotation);
		if (!(cachedTimelineCamera == null))
		{
			cachedAnimationRoot = FindChildWithTag(cachedTimelineCamera, "CameraAnimationRoot");
			PlayCameraAnimation(animSpawnParam);
		}
	}

	public Transform FindChildWithTag(Transform parent, string tag)
	{
		foreach (Transform item in parent)
		{
			if (item.CompareTag(tag))
			{
				return item;
			}
			Transform transform2 = FindChildWithTag(item, tag);
			if (transform2 != null)
			{
				return transform2;
			}
		}
		return null;
	}

	protected override void OnFinish()
	{
		base.OnFinish();
		StopCameraAnimation(animSpawnParam);
		CameraUtil.DestroyTimelineCamera(_World, spawnParam);
	}

	public void PlayCameraAnimation(CameraAnimSpawnParam param)
	{
		Util.SetAnimationRoot(cachedTimelineCamera, cachedAnimationRoot, param.GetBaseParam(_World));
		PlayAnimationClip(param.animationClipName);
	}

	public void StopCameraAnimation(CameraAnimSpawnParam param)
	{
		ResetAnimationNode(param);
	}

	private void PlayAnimationClip(string clipName)
	{
		Animation componentInChildren = cachedAnimationRoot.GetComponentInChildren<Animation>();
		if (!(componentInChildren == null))
		{
			SO_Anim_Common cameraAnims = CameraAnims;
			if (!(cameraAnims == null) && !string.IsNullOrEmpty(clipName) && cameraAnims.TryGetAnim(clipName, out var animInfo))
			{
				componentInChildren.AddClip(animInfo.clip, clipName);
				componentInChildren.Play(clipName);
			}
		}
	}

	private void ResetAnimationNode(CameraAnimSpawnParam param)
	{
		Transform transform = cachedAnimationRoot;
		if (!(transform != null))
		{
			return;
		}
		Animation componentInChildren = transform.GetComponentInChildren<Animation>();
		if (componentInChildren != null && componentInChildren.isPlaying)
		{
			componentInChildren.Stop();
		}
		transform.parent = cachedAnimationRootParent;
		transform.localPosition = Vector3.zero;
		transform.localRotation = Quaternion.identity;
		foreach (Transform item in transform)
		{
			if (item != null)
			{
				item.localPosition = Vector3.zero;
				item.localRotation = Quaternion.identity;
			}
		}
	}
}
