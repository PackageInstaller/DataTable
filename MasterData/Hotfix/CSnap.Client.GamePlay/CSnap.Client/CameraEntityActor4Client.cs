using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Math;
using Cinemachine;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class CameraEntityActor4Client : EntityActor, ICameraActor, IEntityActor, IRenderCamera, ICameraAbilityHandler, ICameraHandler
{
	private CinemachineBrain Brain;

	public bool IsConnected = true;

	[SerializeField]
	public CinemachineVirtualCameraBase mVirtualCam;

	public uint currentOwnerEntityId;

	private const int DefaultWorldCameraFOV = 60;

	protected CinemachineCameraManagerLogicSocket CinemachineCameraManager;

	private bool isInited;

	public uint targetEntityID;

	public Animation animationPlayer;

	public Transform AnimationRoot;

	public SO_Anim_Common soAnimCommon;

	public Transform m_WorldCameraSocketTS;

	public Transform m_WorldCameraLookAtSocketTS;

	public Camera Camera { get; set; }

	public GameObject WorldCameraSocketTS => m_WorldCameraSocketTS.gameObject;

	public GameObject WorldCameraLookAtSocketTS => m_WorldCameraLookAtSocketTS.gameObject;

	public void InitCamera()
	{
		if (Camera == null)
		{
			Camera = Camera.main;
		}
		if (Camera != null && Brain == null)
		{
			Brain = Camera.GetComponent<CinemachineBrain>();
			Brain.m_UpdateMethod = CinemachineBrain.UpdateMethod.ManualUpdate;
		}
		CinemachineCameraManager.SetMainObserver(this);
		isInited = true;
	}

	protected override void OnInit(World world, Entity ownerEntity)
	{
		CinemachineCameraManager = FindLogicSocket<CinemachineCameraManagerLogicSocket>();
		ComponentEventHandler.RegisterComponentAddEvent(ComponentIndex<Game, CameraInfoComponent>.value, OnCameraInfoComponentAdd);
		ComponentEventHandler.RegisterComponentModifyEvent(ComponentIndex<Game, CameraInfoComponent>.value, OnCameraInfoComponentUpdate);
		Signals.Get<ReconnectBattleSignal>().AddListener(OnReconnect);
		InitCamera();
	}

	protected override void OnShutdown()
	{
		isInited = false;
		ComponentEventHandlerForShutDown.UnRegisterComponentAddEvent(ComponentIndex<Game, CameraInfoComponent>.value, OnCameraInfoComponentAdd);
		ComponentEventHandlerForShutDown.UnRegisterComponentModifyEvent(ComponentIndex<Game, CameraInfoComponent>.value, OnCameraInfoComponentUpdate);
		Signals.Get<ReconnectBattleSignal>().RemoveListener(OnReconnect);
	}

	protected virtual void OnReconnect(bool bValue)
	{
		IsConnected = bValue;
	}

	private void OnCameraInfoComponentAdd(Entity e, BaseComponent data)
	{
	}

	private void OnCameraInfoComponentRemove(Entity e, BaseComponent data)
	{
	}

	private void OnCameraInfoComponentUpdate(Entity e, BaseComponent data)
	{
		if (isInited && data is CameraInfoComponent cameraInfoComponent)
		{
			currentOwnerEntityId = cameraInfoComponent.CurrentCameraOwnerEntityId;
			CinemachineCameraManager.OnObserverChange(currentOwnerEntityId);
		}
	}

	public void SetCurrentVirtualCamera(CinemachineVirtualCameraBase newVirtualCamera)
	{
		mVirtualCam = newVirtualCamera;
	}

	private void ChangeObserver()
	{
		if (targetEntityID != 0)
		{
			CameraUtil.SetCameraOwnerEntity(World, targetEntityID);
		}
	}

	public void CameraUpdate(float dt)
	{
		Brain?.ManualUpdate();
	}

	public void UpdateCameraRotation(Quaternion quaternion)
	{
		Camera.transform.rotation = quaternion;
	}

	public float3 GetWorldCameraPosition()
	{
		if (CinemachineCameraManager.currentCamera is CameraFollow cameraFollow)
		{
			return cameraFollow.GetWorldCameraPosition();
		}
		return Camera.transform.position.ToFloat3();
	}

	public float3 GetWorldCameraRotationEuler()
	{
		return Camera.transform.rotation.eulerAngles.ToFloat3();
	}

	public quaternion GetWorldCameraRotationQuat()
	{
		return Camera.transform.rotation.ToQuaternion();
	}

	public float3 GetWorldCameraForward()
	{
		return Camera.transform.forward.ToFloat3();
	}

	public void CameraMonoUpdate(float deltaTime)
	{
		if (IsConnected)
		{
			CinemachineCameraManager.OnSystemUpdate(deltaTime);
		}
	}

	public bool PointIsVisible(float3 targetPoint)
	{
		if (CinemachineCameraManager.mainObserveCamera == null)
		{
			return false;
		}
		CameraFollow mainControlCamera = CinemachineCameraManager.mainControlCamera;
		if (mainControlCamera != null)
		{
			Vector3 vector = mainControlCamera.WorldToViewportPoint(targetPoint.ToVector3());
			float x = vector.x;
			if (x >= 0f && x <= 1f)
			{
				x = vector.y;
				if (x >= 0f)
				{
					return x <= 1f;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	public bool BoundsIsVisible(float3 boundsCenter, float3 boundsSize)
	{
		if (CinemachineCameraManager.mainObserveCamera == null)
		{
			return false;
		}
		if (CinemachineCameraManager.mainControlCamera != null)
		{
			return GeometryUtility.TestPlanesAABB(bounds: new Bounds
			{
				center = boundsCenter.ToVector3(),
				size = boundsSize.ToVector3()
			}, planes: GeometryUtility.CalculateFrustumPlanes(CinemachineCameraManager.mainObserveCamera.Camera));
		}
		return false;
	}

	public void AttachPrefabToCamera(GameObject prefab)
	{
		if (prefab != null)
		{
			prefab.transform.SetParent(Camera.transform);
			prefab.transform.localPosition = Vector3.zero;
			prefab.transform.localRotation = Quaternion.identity;
		}
	}

	public bool TimeLineCameraIsPlaying()
	{
		if (Brain != null && Brain.ActiveVirtualCamera != null)
		{
			return Brain.ActiveVirtualCamera.Priority > 10;
		}
		if (CinemachineCameraManager != null)
		{
			return CinemachineCameraManager.TimeLineCameraIsPlaying();
		}
		return false;
	}

	public void SetCameraAnimationRoot()
	{
	}

	public Transform CreateTimelineCamera(CameraSpawnParam param)
	{
		if (CinemachineCameraManager != null)
		{
			return CinemachineCameraManager.CreateTimelineCamera(param);
		}
		return null;
	}

	public void DestroyTimelineCamera(CameraSpawnParam param)
	{
		if (CinemachineCameraManager != null)
		{
			CinemachineCameraManager.DestroyTimelineCamera(param);
		}
	}

	public void ManualUpdateCameraRotation(World world, float3 rotation)
	{
	}

	public void PlayCameraAnimation(BaseCameraAnimSpawnParam param)
	{
		Util.SetAnimationRoot(transform, AnimationRoot, param);
		PlayAnimationClip(param);
	}

	public void StopCameraAnimation(BaseCameraAnimSpawnParam param)
	{
		ResetAnimationNode(param);
	}

	private void PlayAnimationClip(BaseCameraAnimSpawnParam param)
	{
		Animation animation = animationPlayer;
		if (!(animation == null) && !(soAnimCommon == null))
		{
			string animationClipName = param.animationClipName;
			if (!string.IsNullOrEmpty(animationClipName) && soAnimCommon.TryGetAnim(animationClipName, out var animInfo))
			{
				animation.AddClip(animInfo.clip, animationClipName);
				animation.Play(animationClipName);
			}
		}
	}

	private void ResetAnimationNode(BaseCameraAnimSpawnParam param)
	{
		Transform animationRoot = AnimationRoot;
		if (!(animationRoot != null))
		{
			return;
		}
		Animation animation = animationPlayer;
		if (animation != null && animation.isPlaying)
		{
			animation.Stop();
		}
		animationRoot.parent = base.transform;
		animationRoot.localPosition = Vector3.zero;
		animationRoot.localRotation = Quaternion.identity;
		foreach (Transform item in animationRoot)
		{
			if (item != null)
			{
				item.localPosition = Vector3.zero;
				item.localRotation = Quaternion.identity;
			}
		}
	}

	public bool GetCameraEffectExist(CameraEffectLayer layer)
	{
		return CinemachineCameraManager.GetCameraEffectExist(layer);
	}

	public void RemoveAllCameraEffectOnLayer(CameraEffectLayer layer)
	{
		CinemachineCameraManager.RemoveAllCameraEffectOnLayer(layer);
	}
}
