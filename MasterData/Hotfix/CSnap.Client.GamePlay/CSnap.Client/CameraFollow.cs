using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Math;
using Cinemachine;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class CameraFollow : MonoBehaviour, ILogicCamera
{
	public static float NearClipPlane = 0.1f;

	public bool isUserControlled;

	public Vector3 startingRotation;

	public Vector3 startingPosition;

	private CameraSpawnParam cachedSpawnParam;

	public Action OnLateUpdate;

	public CameraFollowType currentCameraType;

	public Transform AnimationRoot;

	public const string deathCameraFollowPointName = "Root";

	public List<CinemachineVirtualCamera> deathCameras = new List<CinemachineVirtualCamera>();

	public IVirtualCamera _internalVcam;

	private IStateDrivenVirtualCamera _internalStateDrivenVirtualCamera;

	public ICinemachineCamera _internalCinemachineCameraPreFrame;

	public Transform followMesh;

	public ICameraDataController cameraDataController;

	private CameraData _cameraData;

	public static string DeathCameraTag = "DeathCamera";

	private static Matrix4x4 s_Matrix = Matrix4x4.identity;

	public ICinemachineCamera activeCinemachineCamera => _internalVcam.activeChild;

	private IStateDrivenVirtualCamera InternalStateDrivenVirtualCamera
	{
		get
		{
			if (_internalStateDrivenVirtualCamera == null)
			{
				_internalStateDrivenVirtualCamera = _internalVcam as IStateDrivenVirtualCamera;
			}
			return _internalStateDrivenVirtualCamera;
		}
	}

	public Transform follow
	{
		get
		{
			return _internalVcam?.follow;
		}
		set
		{
			_internalVcam.follow = value;
		}
	}

	public Transform lookAt
	{
		get
		{
			return _internalVcam?.lookAt;
		}
		set
		{
			_internalVcam.lookAt = value;
		}
	}

	public bool isActivated
	{
		get
		{
			if (_internalVcam != null)
			{
				return _internalVcam.isActivated;
			}
			return false;
		}
	}

	public object proxy => _internalVcam.proxy;

	public GameObject vcamGameObj => gameObject;

	public Vector3 position => _cameraData.position;

	public Quaternion rotation => _cameraData.rotation;

	public float fieldOfView => _cameraData.fov;

	public float aspect
	{
		get
		{
			if (_cameraData.sensorHeight != 0f)
			{
				return _cameraData.sensorWidth / _cameraData.sensorHeight;
			}
			return 1f;
		}
	}

	public event Action<IVirtualCamera, IVirtualCamera> onVirtualCameraActivated;

	public event Action<IVirtualCamera, IVirtualCamera> OnVirtualCameraActivated;

	public float3 GetWorldCameraPosition()
	{
		return _cameraData.position.ToFloat3();
	}

	public float3 ForcePopulateWorldCameraPosition()
	{
		if (_internalVcam != null)
		{
			_internalVcam.PopulateCameraData(ref _cameraData);
		}
		return _cameraData.position.ToFloat3();
	}

	public float3 GetWorldCameraRotation()
	{
		return _cameraData.rotation.eulerAngles.ToFloat3();
	}

	public void OnViewUpdate(float dt)
	{
	}

	public void SetProperty(int nameHash, float value, int type)
	{
		InternalStateDrivenVirtualCamera?.SetParameter(nameHash, value, type);
	}

	public void SetBool(int nameHash, bool value)
	{
		InternalStateDrivenVirtualCamera?.SetBool(nameHash, value);
	}

	public void SetFloat(int nameHash, float value)
	{
		InternalStateDrivenVirtualCamera?.SetFloat(nameHash, value);
	}

	public void SetInt(int nameHash, int value)
	{
		InternalStateDrivenVirtualCamera?.SetInt(nameHash, value);
	}

	public void SetTrigger(int nameHash)
	{
		InternalStateDrivenVirtualCamera?.SetTrigger(nameHash);
	}

	public void ForceCameraPosition(Vector3 pos, Quaternion rot)
	{
		if (_internalVcam != null)
		{
			_internalVcam.ForceCameraPosition(pos, rot);
			if (_cameraData != null)
			{
				_internalVcam.PopulateCameraData(ref _cameraData);
			}
		}
	}

	public CameraData GetCameraData()
	{
		throw new NotImplementedException();
	}

	private void Awake()
	{
		deathCameras = new List<CinemachineVirtualCamera>();
		foreach (object item in base.transform)
		{
			Transform transform = item as Transform;
			if (transform != null && transform.CompareTag(DeathCameraTag))
			{
				CinemachineVirtualCamera component = transform.GetComponent<CinemachineVirtualCamera>();
				if (component != null)
				{
					deathCameras.Add(component);
				}
			}
		}
	}

	public void Activate()
	{
		if (!_internalVcam.isActivated)
		{
			_internalVcam.Activate();
		}
	}

	public virtual void ApplySpawnParam(CameraSpawnParam param)
	{
		cachedSpawnParam = param;
		startingPosition = param.position;
		startingRotation = param.rotationEuler;
		SetPriority(param.priority);
	}

	public virtual void ApplyAnimSpawnParam(BaseCameraAnimSpawnParam param)
	{
		if (AnimationRoot != null)
		{
			Util.SetAnimationRoot(transform, AnimationRoot, param);
		}
	}

	public void ForceInitCameraPos()
	{
		Transform transform = follow;
		if (transform != null)
		{
			Quaternion identity = Quaternion.identity;
			Vector3 zero = Vector3.zero;
			if (cachedSpawnParam.cameraPrefabName != "")
			{
				identity = Quaternion.Euler(startingRotation.x, startingRotation.y, startingRotation.z);
			}
			else
			{
				identity = ((cameraDataController == null || cameraDataController.OwnerInfo == null) ? Quaternion.Euler(_internalVcam.follow.rotation.eulerAngles + new Vector3(0f - startingRotation.x, startingRotation.y)) : cameraDataController.OwnerInfo.Rotation);
			}
			if (cachedSpawnParam.cameraPrefabName != "")
			{
				zero = cachedSpawnParam.position;
			}
			else
			{
				Vector3 vector = identity * Vector3.forward;
				Vector3 rhs = Vector3.Cross(Vector3.up, vector);
				Vector3 vector2 = vector * -1f * startingPosition.z;
				Vector3 vector3 = rhs.normalized * startingPosition.x;
				Vector3 vector4 = Vector3.Cross(vector, rhs).normalized * startingPosition.y;
				zero = transform.transform.position + vector3 + vector4 + vector2;
			}
			ForceCameraPosition(zero, identity);
		}
	}

	public void Deactivate()
	{
		if (AnimationRoot != null)
		{
			AnimationRoot.parent = transform;
		}
		if (_internalVcam != null && _internalVcam.isActivated)
		{
			_internalVcam.Deactivate();
		}
		followMesh = null;
	}

	public void ForceInitUpdate(float dt)
	{
		if (_internalVcam != null)
		{
			if (_internalStateDrivenVirtualCamera is CinemachineStateDrivenCameraHandle cinemachineStateDrivenCameraHandle)
			{
				cinemachineStateDrivenCameraHandle.ForceUpdateAnimator(dt);
			}
			_internalVcam.UpdateCameraState(dt);
			_internalVcam.PopulateCameraData(ref _cameraData);
		}
	}

	private void OnDisable()
	{
		Deactivate();
		if (_internalVcam != null)
		{
			_internalVcam = null;
		}
		_internalCinemachineCameraPreFrame = null;
	}

	public void CameraUpdate(float dt)
	{
		if (cameraDataController == null)
		{
			return;
		}
		if (cameraDataController != null)
		{
			if (isUserControlled)
			{
				cameraDataController.CameraData = _cameraData;
			}
			else
			{
				CameraData cameraData = cameraDataController.CameraData;
				transform.position = cameraData.position;
				transform.rotation = cameraData.rotation;
			}
			if (_internalVcam != null)
			{
				_internalVcam.aimPoint = cameraDataController.OwnerInfo.AimPoint;
			}
		}
		else
		{
			Debug.LogError("[CameraFollow] '" + name + "' still Update but Data Controller is Empty.");
		}
	}

	public void CameraLateUpdate(float dt)
	{
		OnLateUpdate?.Invoke();
		_internalVcam.PopulateCameraData(ref _cameraData);
	}

	public void SetDataController(ICameraDataController newCameraDataController)
	{
		cameraDataController = newCameraDataController;
		_cameraData = cameraDataController.CameraData;
		_internalVcam.SetCameraDataController(cameraDataController);
	}

	public int GetPriority()
	{
		if (_internalVcam != null)
		{
			return _internalVcam.priority;
		}
		return -1;
	}

	public void SetPriority(int priority)
	{
		if (_internalVcam != null)
		{
			_internalVcam.priority = priority;
		}
	}

	public void SetFollowTarget(World world, Entity ownerEntity)
	{
		if (AnimationRoot != null)
		{
			return;
		}
		EntityActor entityActor = world.GetEntityActor<EntityActor>(ownerEntity);
		if (entityActor == null || !(entityActor is ICameraHandler cameraHandler) || _internalVcam == null || cameraHandler == null)
		{
			return;
		}
		if (cameraHandler.WorldCameraSocketTS != null)
		{
			_internalVcam.follow = cameraHandler.WorldCameraSocketTS.transform;
		}
		if (cameraHandler.WorldCameraLookAtSocketTS != null)
		{
			_internalVcam.lookAt = cameraHandler.WorldCameraLookAtSocketTS.transform;
		}
		RolePawnAvatarLoaderLogicSocket rolePawnAvatarLoaderLogicSocket = entityActor.FindLogicSocket<RolePawnAvatarLoaderLogicSocket>();
		if (rolePawnAvatarLoaderLogicSocket != null)
		{
			if (rolePawnAvatarLoaderLogicSocket.LoadComplete)
			{
				SetDeathCameras(rolePawnAvatarLoaderLogicSocket);
			}
			else
			{
				rolePawnAvatarLoaderLogicSocket.MeshLoadCompleteCallBack = (BaseMeshLoader.MeshLoadCompleteCallback)Delegate.Combine(rolePawnAvatarLoaderLogicSocket.MeshLoadCompleteCallBack, new BaseMeshLoader.MeshLoadCompleteCallback(OnMeshLoadComplete));
			}
		}
	}

	public void SetDeathCameras(RolePawnAvatarLoaderLogicSocket rolePawnAvatarLoaderLogicSocket)
	{
		Transform transform = (followMesh = rolePawnAvatarLoaderLogicSocket.FindTransformFromAvatarMesh("Root"));
		if (!(transform != null))
		{
			return;
		}
		foreach (CinemachineVirtualCamera deathCamera in deathCameras)
		{
			deathCamera.LookAt = transform;
		}
	}

	public void OnMeshLoadComplete(AssetLogicLoader loader)
	{
		if (cameraDataController != null)
		{
			RolePawnAvatarLoaderLogicSocket rolePawnAvatarLoaderLogicSocket = cameraDataController.World.GetEntityActor<EntityActor>(cameraDataController.Entity).FindLogicSocket<RolePawnAvatarLoaderLogicSocket>();
			if (rolePawnAvatarLoaderLogicSocket != null)
			{
				rolePawnAvatarLoaderLogicSocket.MeshLoadCompleteCallBack = (BaseMeshLoader.MeshLoadCompleteCallback)Delegate.Remove(rolePawnAvatarLoaderLogicSocket.MeshLoadCompleteCallBack, new BaseMeshLoader.MeshLoadCompleteCallback(OnMeshLoadComplete));
				SetDeathCameras(rolePawnAvatarLoaderLogicSocket);
			}
		}
	}

	public Vector3 WorldToViewportPoint(Vector3 worldPos)
	{
		Vector3 vector = InverseTransformPoint(worldPos);
		if (vector.z == 0f)
		{
			return Vector3.zero;
		}
		Vector3 vector2 = vector / vector.z - Vector3.forward;
		Vector3 result = default;
		float num = Mathf.Tan(_cameraData.fov * 0.5f * (MathF.PI / 180f));
		result.x = 0.5f + vector2.x / (num * 2f * aspect);
		result.y = 0.5f + vector2.y / (num * 2f);
		result.z = vector.z;
		return result;
	}

	public Ray ViewportPointToRay(Vector3 viewportPos)
	{
		viewportPos.z = NearClipPlane;
		Vector3 vector = ViewportDirectionToPoint(viewportPos);
		Vector3 origin = TransformPoint(vector * viewportPos.z);
		Vector3 direction = TransformDirection(vector);
		return new Ray(origin, direction);
	}

	public Vector3 ViewportDirectionToPoint(Vector3 viewportPos)
	{
		Vector3 result = default;
		float num = Mathf.Tan(_cameraData.fov * 0.5f * (MathF.PI / 180f));
		result.x = (viewportPos.x - 0.5f) * num * 2f * aspect;
		result.y = (viewportPos.y - 0.5f) * num * 2f;
		result.z = 1f;
		return result;
	}

	public Vector3 ViewportToWorldPoint(Vector3 viewportPos)
	{
		Vector3 vector = default;
		float num = Mathf.Tan(_cameraData.fov * 0.5f * (MathF.PI / 180f));
		vector.x = (viewportPos.x - 0.5f) * num * 2f * aspect;
		vector.y = (viewportPos.y - 0.5f) * num * 2f;
		vector.z = 1f;
		return TransformPoint(vector * viewportPos.z);
	}

	public Vector3 TransformPoint(Vector3 pos)
	{
		s_Matrix = Matrix4x4.TRS(position, rotation, Vector3.one);
		return s_Matrix.MultiplyPoint3x4(pos);
	}

	public Vector3 InverseTransformPoint(Vector3 pos)
	{
		s_Matrix = Matrix4x4.TRS(position, rotation, Vector3.one);
		return s_Matrix.inverse.MultiplyPoint3x4(pos);
	}

	public Vector3 TransformDirection(Vector3 dir)
	{
		return rotation * dir;
	}
}
