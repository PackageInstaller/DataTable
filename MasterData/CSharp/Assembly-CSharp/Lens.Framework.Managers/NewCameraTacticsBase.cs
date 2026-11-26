using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Cinemachine;
using Lens.Gameplay.Managers.Config;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Setting;
using UnityEngine;

namespace Lens.Framework.Managers;

public class NewCameraTacticsBase : IClass
{
	private bool m_ForceEnterBlendOnce;

	public int cameraTacticsId;

	public ECameraType cameraType;

	public ECameraPriorityType cameraPriorityType;

	public GameObject cinemachineCameraPrefab;

	public CinemachineVirtualCamera cineMachineCamera;

	public CinemachinePOV pov;

	public CinemachineFramingTransposer transposer;

	public VirtualCameraInputProvider inputProvider;

	public WorldCinemachineCollider collider;

	public CinemachineCameraOffset cinemachineCameraOffset;

	public ColliderProbe colliderProbe;

	public bool freezePinch;

	protected Vector3 m_LookAtSmoothSpeed = Vector3.zero;

	protected Vector3 m_FollowSmoothSpeed = Vector3.zero;

	protected bool p_isBlending;

	public bool isBlending;

	public CameraConfig defaultConfig;

	public BlendDefinitionCustom blendDefinitionCustom;

	public BlendHintDefinitionCustom blendHintDefinitionCustom;

	public EBlendType blendType;

	private bool m_isAutoDispose;

	private List<CameraComponent> m_cameraComponents = new List<CameraComponent>();

	public readonly bool canRotate;

	private bool m_dampingOverrideApplied;

	private Vector3 m_recordedDamping;

	private ECameraPriorityType m_defaultCameraPriorityType;

	public bool enable { get; protected set; }

	public bool lastFrameEnable { get; set; }

	public bool editorIsBlending => p_isBlending;

	public ECameraState cameraState { get; private set; }

	public List<CameraComponent> CameraComponents => m_cameraComponents;

	public float DefaultFOV { get; protected set; }

	public float DefaultDutch { get; protected set; }

	public float DefaultDis { get; protected set; }

	public Vector3 DefaultDamping { get; protected set; }

	public float DefaultSoftZoneWidth { get; protected set; }

	public float DefaultSoftZoneHeight { get; protected set; }

	public Vector3 DefaultOffset { get; protected set; }

	public Vector3 DefaultCameraOffset { get; protected set; }

	public float DefaultMinX { get; protected set; }

	public float DefaultMaxX { get; protected set; }

	public float DefaultMinY { get; protected set; }

	public float DefaultMaxY { get; protected set; }

	public float DefaultScreenX { get; protected set; } = 0.5f;

	public float DefaultScreenY { get; protected set; } = 0.5f;

	public float DefaultVerticalMaxSpeed { get; protected set; }

	public float DefaultHorizontalMaxSpeed { get; protected set; }

	public LayerMask defaultColliderLayerMask { get; protected set; }

	public Vector3 RecordedDamping => m_recordedDamping;

	public ECameraPriorityType DefaultCameraPriorityType
	{
		get
		{
			return m_defaultCameraPriorityType;
		}
		set
		{
			cameraPriorityType = value;
			m_defaultCameraPriorityType = value;
		}
	}

	public Vector3 postion
	{
		get
		{
			if ((bool)cineMachineCamera)
			{
				return cineMachineCamera.transform.position;
			}
			return Vector3.zero;
		}
		set
		{
			if ((bool)cineMachineCamera)
			{
				cineMachineCamera.transform.position = value;
			}
		}
	}

	public Quaternion rotation
	{
		get
		{
			if ((bool)cineMachineCamera)
			{
				return cineMachineCamera.transform.rotation;
			}
			return Quaternion.identity;
		}
		set
		{
			if ((bool)cineMachineCamera)
			{
				cineMachineCamera.transform.rotation = value;
			}
		}
	}

	public uint objIndex { get; set; }

	public int version { get; set; }

	public virtual void Initialize(GameObject cameraPrefab, GameObject parent, ECameraType type, bool isAutoDispose, bool isSetParent = true)
	{
		blendType = EBlendType.None;
		cameraType = type;
		m_isAutoDispose = isAutoDispose;
		cinemachineCameraPrefab = cameraPrefab;
		if (isSetParent)
		{
			cinemachineCameraPrefab.transform.SetParent(parent.transform);
		}
		InitializeComponent();
		InitializeDefaultParam();
	}

	protected virtual void InitializeComponent()
	{
		cineMachineCamera = cinemachineCameraPrefab.GetComponent<CinemachineVirtualCamera>();
		cineMachineCamera.enabled = true;
		inputProvider = cinemachineCameraPrefab.GetComponent<VirtualCameraInputProvider>();
		if (!cineMachineCamera.TryGetComponent<CinemachineCameraOffset>(out cinemachineCameraOffset))
		{
			cinemachineCameraOffset = cineMachineCamera.gameObject.AddComponent<CinemachineCameraOffset>();
			cinemachineCameraOffset.m_ApplyAfter = CinemachineCore.Stage.Body;
			cinemachineCameraOffset.m_Offset = Vector3.zero;
		}
		pov = cineMachineCamera.GetCinemachineComponent<CinemachinePOV>();
		transposer = cineMachineCamera.GetCinemachineComponent<CinemachineFramingTransposer>();
		cineMachineCamera.TryGetComponent<ColliderProbe>(out colliderProbe);
		if (cineMachineCamera.TryGetComponent<WorldCinemachineCollider>(out collider))
		{
			defaultColliderLayerMask = collider.collideAgainst;
			if ((bool)cinemachineCameraOffset)
			{
				collider.SetCinemachineCameraOffset(cinemachineCameraOffset);
			}
		}
		foreach (CameraComponent cameraComponent in m_cameraComponents)
		{
			cameraComponent.Init(this, cineMachineCamera);
		}
	}

	protected virtual void InitializeDefaultParam()
	{
		DefaultFOV = cineMachineCamera.m_Lens.FieldOfView;
		DefaultDutch = cineMachineCamera.m_Lens.Dutch;
		if (transposer != null)
		{
			DefaultDis = transposer.m_CameraDistance;
			DefaultDamping = new Vector3(transposer.m_XDamping, transposer.m_YDamping, transposer.m_ZDamping);
			DefaultOffset = transposer.m_TrackedObjectOffset;
			DefaultSoftZoneWidth = transposer.m_SoftZoneWidth;
			DefaultSoftZoneHeight = transposer.m_SoftZoneHeight;
			DefaultScreenX = transposer.m_ScreenX;
			DefaultScreenY = transposer.m_ScreenY;
		}
		else
		{
			DefaultDis = 0f;
			DefaultDamping = Vector3.zero;
			DefaultOffset = Vector3.zero;
			DefaultSoftZoneWidth = 0f;
			DefaultSoftZoneHeight = 0f;
		}
		if (cinemachineCameraOffset != null)
		{
			DefaultCameraOffset = cinemachineCameraOffset.m_Offset;
		}
		else
		{
			DefaultCameraOffset = Vector3.zero;
		}
		if (pov != null)
		{
			DefaultMinX = pov.m_HorizontalAxis.m_MinValue;
			DefaultMaxX = pov.m_HorizontalAxis.m_MaxValue;
			DefaultMinY = pov.m_VerticalAxis.m_MinValue;
			DefaultMaxY = pov.m_VerticalAxis.m_MaxValue;
			DefaultHorizontalMaxSpeed = pov.m_HorizontalAxis.m_MaxSpeed;
			DefaultVerticalMaxSpeed = pov.m_VerticalAxis.m_MaxSpeed;
		}
	}

	public virtual void Update()
	{
		if (BattleManager.IsInBattle(EntityManager.MainPlayer))
		{
			OnLimitDistance();
		}
	}

	public virtual void CompleteRotateCam()
	{
	}

	public void RefreshLastFrameEnable()
	{
		lastFrameEnable = cineMachineCamera.enabled;
	}

	public void ForceEnterBlendOnce()
	{
		m_ForceEnterBlendOnce = true;
		lastFrameEnable = false;
	}

	public bool IsForceEnterBlendOnce()
	{
		return m_ForceEnterBlendOnce;
	}

	public void ClearForceEnterBlendOnce()
	{
		m_ForceEnterBlendOnce = false;
	}

	public virtual void UpdateNode()
	{
		UpdateLookAtNode();
		UpdateFollowNode();
	}

	public virtual void BindCameraTargetsForImmediateUpdate(Transform follow, Transform lookAt)
	{
		if (!(cineMachineCamera == null))
		{
			cineMachineCamera.Follow = follow;
			cineMachineCamera.LookAt = lookAt;
		}
	}

	public virtual void UpdateLookAtNode()
	{
		Transform followTransform = CameraManager.GetFollowTransform();
		GameObject lookAtNode = CameraManager.GetLookAtNode();
		if (followTransform == null)
		{
			EntityHandle controllingEntity = EntityManager.ControllingEntity;
			if (controllingEntity != null)
			{
				lookAtNode.transform.position = Vector3.SmoothDamp(lookAtNode.transform.position, controllingEntity.entity.transform.position, ref m_LookAtSmoothSpeed, CameraManager.lookAtLerpSpeed);
				lookAtNode.transform.rotation = controllingEntity.entity.transform.rotation;
			}
		}
		else
		{
			lookAtNode.transform.position = followTransform.position;
			lookAtNode.transform.rotation = followTransform.rotation;
		}
	}

	public virtual void UpdateFollowNode()
	{
		Transform followTransform = CameraManager.GetFollowTransform();
		GameObject followNode = CameraManager.GetFollowNode();
		if (followTransform == null)
		{
			EntityHandle controllingEntity = EntityManager.ControllingEntity;
			if (controllingEntity != null)
			{
				_ = Vector3.zero;
				followNode.transform.position = Vector3.SmoothDamp(followNode.transform.position, controllingEntity.entity.transform.position, ref m_FollowSmoothSpeed, CameraManager.lookAtLerpSpeed);
				followNode.transform.rotation = controllingEntity.entity.transform.rotation;
				followNode.transform.position = followNode.transform.position;
				followNode.transform.rotation = followNode.transform.rotation;
			}
		}
		else
		{
			followNode.transform.position = followTransform.position;
			followNode.transform.rotation = followTransform.rotation;
		}
	}

	public virtual void LateUpdate()
	{
		foreach (CameraComponent cameraComponent in m_cameraComponents)
		{
			cameraComponent.Update();
		}
	}

	public virtual void Dispose()
	{
	}

	public virtual void OnReset()
	{
		StopAllBehavior();
		cameraState = ECameraState.Close;
		cameraType = ECameraType.None;
		m_dampingOverrideApplied = false;
		blendDefinitionCustom.IsValid = false;
		blendHintDefinitionCustom.IsValid = false;
		lastFrameEnable = false;
		m_ForceEnterBlendOnce = false;
		if ((bool)cineMachineCamera)
		{
			cineMachineCamera.enabled = false;
		}
		if (m_isAutoDispose)
		{
			UnityEngine.Object.DestroyImmediate(cinemachineCameraPrefab);
			cinemachineCameraPrefab = null;
		}
	}

	public virtual void OnSwitchEnter()
	{
		cameraState = ECameraState.Foreground;
		p_isBlending = true;
		enable = true;
		blendType = EBlendType.Enter;
		if (pov != null)
		{
			pov.UpdateInputAxisProvider();
		}
		foreach (CameraComponent cameraComponent in m_cameraComponents)
		{
			cameraComponent.OnEnter();
		}
		if (CameraManager.isPassiveSwitchExit)
		{
			CameraManager.ApplyCameraCollider(collider);
		}
	}

	public virtual void OnSwitchEnterFinish()
	{
		ClearForceEnterBlendOnce();
		p_isBlending = false;
		blendType = EBlendType.None;
		inputProvider?.SetEnable(enable: true);
		if (!CameraManager.isPassiveSwitchExit)
		{
			CameraManager.ApplyCameraCollider(collider);
		}
	}

	public virtual void OnSwitchExit()
	{
		if (cameraState != ECameraState.Close)
		{
			cameraState = ECameraState.Background;
		}
		p_isBlending = true;
		blendType = EBlendType.Exit;
		inputProvider?.SetEnable(enable: false);
		foreach (CameraComponent cameraComponent in m_cameraComponents)
		{
			cameraComponent.OnExit();
		}
	}

	public virtual void OnSwitchExitAndComplete()
	{
		foreach (CameraComponent cameraComponent in m_cameraComponents)
		{
			cameraComponent.OnExitAndComplete();
		}
	}

	public virtual void OnSwitchExitFinish()
	{
		enable = false;
		p_isBlending = false;
		blendType = EBlendType.None;
		blendDefinitionCustom.IsValid = false;
		blendHintDefinitionCustom.IsValid = false;
	}

	public virtual bool TryOverrideOutgoingBlend(NewCameraTacticsBase incomingTactics, out CinemachineBlendDefinition blend)
	{
		blend = default;
		return false;
	}

	public virtual bool TryOverrideIncomingBlend(NewCameraTacticsBase outgoingTactics, out CinemachineBlendDefinition blend)
	{
		blend = default;
		return false;
	}

	protected virtual void OnLimitDistance()
	{
	}

	public virtual void OnEnterBattle()
	{
	}

	public virtual void OnExitBattle()
	{
	}

	public virtual bool CanFlotGunFollow()
	{
		return true;
	}

	public virtual void OnSetFixFollowCameraOffset(EntityHandle entity)
	{
	}

	public void SetCameraPOVHV(float h, float v)
	{
		if (!(pov == null))
		{
			pov.m_HorizontalAxis.Value = h;
			pov.m_VerticalAxis.Value = v;
		}
	}

	public void SetCameraOwner(Transform cameraOwner)
	{
		collider?.SetCameraOwner(cameraOwner);
	}

	public float GetCameraPovH()
	{
		if (pov == null)
		{
			return 0f;
		}
		return pov.m_HorizontalAxis.Value;
	}

	public float GetCameraPovV()
	{
		if (pov == null)
		{
			return 0f;
		}
		return pov.m_VerticalAxis.Value;
	}

	public Vector3 GetCameraTrackedObjectOffset()
	{
		if (transposer == null)
		{
			return Vector3.zero;
		}
		return transposer.m_TrackedObjectOffset;
	}

	public float GetCameraDis()
	{
		if (transposer == null)
		{
			return 0f;
		}
		return transposer.m_CameraDistance;
	}

	public void SetCameraPOVHorizontal(float h)
	{
		if (!(pov == null))
		{
			pov.m_HorizontalAxis.Value = h;
			pov.m_HorizontalAxis.m_InputAxisValue = 0f;
		}
	}

	public void SetCameraPOVVertical(float v)
	{
		if (!(pov == null))
		{
			pov.m_VerticalAxis.Value = v;
			pov.m_VerticalAxis.m_InputAxisValue = 0f;
		}
	}

	public void SetCameraSpeed(float num, bool isDefalut = false)
	{
		if (!(pov == null))
		{
			pov.m_VerticalAxis.m_MaxSpeed = num;
			pov.m_HorizontalAxis.m_MaxSpeed = num;
			if (isDefalut)
			{
				DefaultHorizontalMaxSpeed = pov.m_HorizontalAxis.m_MaxSpeed;
				DefaultVerticalMaxSpeed = pov.m_VerticalAxis.m_MaxSpeed;
			}
		}
	}

	protected static IReadOnlyList<int> QueryCameraSpeedList(GameClientConstType normalType, GameClientConstType gamepadType)
	{
		if (InputManager.IsEnableGamePad)
		{
			IReadOnlyList<int> readOnlyList = TDGameClientTable.QueryList(gamepadType);
			if (readOnlyList != null && readOnlyList.Count > 0)
			{
				return readOnlyList;
			}
		}
		return TDGameClientTable.QueryList(normalType);
	}

	public void LoadSpeedAndDampingSettings()
	{
		int settingValue = GameSettingManager.GetSettingValue(SettingType.CameraSpeed, 0);
		IReadOnlyList<int> readOnlyList = QueryCameraSpeedList(GameClientConstType.CAMERA_SPEED, GameClientConstType.CAMERA_SPEED_GAMEPAD);
		if (settingValue < 1)
		{
			MJLog.LogError("相机速度档位异常");
			return;
		}
		if (readOnlyList == null || settingValue > readOnlyList.Count)
		{
			MJLog.LogError("相机速度数值配置异常");
			return;
		}
		float num = (float)readOnlyList.get_Item(settingValue - 1) * 0.01f;
		SetCameraSpeed(num, isDefalut: true);
		int settingValue2 = GameSettingManager.GetSettingValue(SettingType.SoftCamera, 0);
		IReadOnlyList<IReadOnlyList<int>> readOnlyList2 = TDGameClientTable.GetData("SOFT_CAMERA_SET").listListVal();
		IReadOnlyList<IReadOnlyList<int>> readOnlyList3 = TDGameClientTable.GetData("SOFT_CAMERA_TIME").listListVal();
		IReadOnlyList<int> readOnlyList4 = readOnlyList2.get_Item(settingValue2);
		IReadOnlyList<int> readOnlyList5 = readOnlyList3.get_Item(settingValue2);
		SetDamping((float)readOnlyList4.get_Item(0) * 0.01f, (float)readOnlyList4.get_Item(1) * 0.01f, (float)readOnlyList4.get_Item(2) * 0.01f, (float)readOnlyList5.get_Item(0) * 0.01f, (float)readOnlyList5.get_Item(1) * 0.01f);
	}

	public void SetCameraFov(float num)
	{
		cineMachineCamera.m_Lens.FieldOfView = num;
	}

	public float GetCameraFov()
	{
		return cineMachineCamera.m_Lens.FieldOfView;
	}

	public void SetDefaultParams(NewCameraTacticsBase sourceTactics)
	{
		DefaultFOV = sourceTactics.DefaultFOV;
		DefaultDutch = sourceTactics.DefaultDutch;
		DefaultDamping = sourceTactics.DefaultDamping;
		DefaultDis = sourceTactics.DefaultDis;
		DefaultOffset = sourceTactics.DefaultOffset;
		DefaultSoftZoneWidth = sourceTactics.DefaultSoftZoneWidth;
		DefaultSoftZoneHeight = sourceTactics.DefaultSoftZoneHeight;
		DefaultCameraOffset = sourceTactics.DefaultCameraOffset;
		DefaultScreenX = sourceTactics.DefaultScreenX;
		DefaultScreenY = sourceTactics.DefaultScreenY;
	}

	public void SetPovDefaultParams(NewCameraTacticsBase sourceTactics)
	{
		DefaultMaxX = sourceTactics.DefaultMaxX;
		DefaultMaxY = sourceTactics.DefaultMaxY;
		DefaultMinX = sourceTactics.DefaultMinX;
		DefaultMinY = sourceTactics.DefaultMinY;
		DefaultVerticalMaxSpeed = sourceTactics.DefaultVerticalMaxSpeed;
		DefaultHorizontalMaxSpeed = sourceTactics.DefaultHorizontalMaxSpeed;
	}

	public void SetCameraDefaultFov(float num)
	{
		cineMachineCamera.m_Lens.FieldOfView = num;
		DefaultFOV = num;
	}

	public void SetCameraDefaultOffset(Vector3 offset, bool isApply)
	{
		DefaultOffset = offset;
		if (isApply)
		{
			transposer.m_TrackedObjectOffset = offset;
		}
	}

	public void SetCameraScreenOffset(Vector2 offset)
	{
		transposer.m_ScreenX = offset.x;
		transposer.m_ScreenY = offset.y;
	}

	public void SetCameraDis(float num, bool isAbsoult = true)
	{
		if (!(transposer == null))
		{
			if (isAbsoult)
			{
				transposer.m_CameraDistance = num;
			}
			else
			{
				transposer.m_CameraDistance += num;
			}
		}
	}

	public void SetCameraMinDis(float num, bool isAbsoult = true)
	{
		if (!(transposer == null))
		{
			if (isAbsoult)
			{
				transposer.m_MinimumDistance = num;
			}
			else
			{
				transposer.m_MinimumDistance += num;
			}
		}
	}

	public void SetCameraMaxDis(float num, bool isAbsoult = true)
	{
		if (!(transposer == null))
		{
			if (isAbsoult)
			{
				transposer.m_MaximumDistance = num;
			}
			else
			{
				transposer.m_MaximumDistance += num;
			}
		}
	}

	public void SetCameraScreen(float x, float y, bool isAbsoult = true)
	{
		if (!(transposer == null))
		{
			if (isAbsoult)
			{
				transposer.m_ScreenX = x;
				transposer.m_ScreenY = y;
			}
			else
			{
				transposer.m_ScreenX += x;
				transposer.m_ScreenY += y;
			}
		}
	}

	public void RemoveColliderLayer(string layerName)
	{
		collider.collideAgainst = collider.collideAgainst.RemoveFromMask(layerName);
	}

	public void ResetColliderLayer()
	{
		collider.collideAgainst = defaultColliderLayerMask;
	}

	public void SetCameraTrackedObjectOffset(Vector3 offset, bool isAbsoult = true)
	{
		if (!(transposer == null))
		{
			if (isAbsoult)
			{
				transposer.m_TrackedObjectOffset = offset;
			}
			else
			{
				transposer.m_TrackedObjectOffset += offset;
			}
		}
	}

	public void SetCameraDamping(Vector3 damping)
	{
		if (!(transposer == null))
		{
			if (CameraManager.IsCameraTypeDampingOverridden(cameraType))
			{
				m_recordedDamping = damping;
				return;
			}
			transposer.m_XDamping = damping.x;
			transposer.m_YDamping = damping.y;
			transposer.m_ZDamping = damping.z;
		}
	}

	public void SetDamping(float x, float y, float z, float upTime, float downTime)
	{
		DefaultDamping = new Vector3(x, y, z);
		pov.m_HorizontalAxis.m_AccelTime = upTime;
		pov.m_HorizontalAxis.m_DecelTime = downTime;
		pov.m_VerticalAxis.m_AccelTime = upTime;
		pov.m_VerticalAxis.m_DecelTime = downTime;
		if (CameraManager.IsCameraTypeDampingOverridden(cameraType))
		{
			m_recordedDamping = new Vector3(x, y, z);
			return;
		}
		transposer.m_XDamping = x;
		transposer.m_YDamping = y;
		transposer.m_ZDamping = z;
	}

	public Vector3 GetCameraDamping()
	{
		if (transposer == null)
		{
			return Vector3.zero;
		}
		return new Vector3(transposer.m_XDamping, transposer.m_YDamping, transposer.m_ZDamping);
	}

	internal void ApplyDampingOverride(Vector3 damping)
	{
		if (!(transposer == null))
		{
			if (!m_dampingOverrideApplied)
			{
				m_recordedDamping = new Vector3(transposer.m_XDamping, transposer.m_YDamping, transposer.m_ZDamping);
				m_dampingOverrideApplied = true;
			}
			transposer.m_XDamping = damping.x;
			transposer.m_YDamping = damping.y;
			transposer.m_ZDamping = damping.z;
		}
	}

	internal void RestoreDampingFromOverride()
	{
		if (!(transposer == null) && m_dampingOverrideApplied)
		{
			m_dampingOverrideApplied = false;
			transposer.m_XDamping = m_recordedDamping.x;
			transposer.m_YDamping = m_recordedDamping.y;
			transposer.m_ZDamping = m_recordedDamping.z;
		}
	}

	public void SetCameraRotateX(float rotate, bool isAbsolute = false)
	{
		if (!(pov == null))
		{
			if (isAbsolute)
			{
				pov.m_HorizontalAxis.Value = rotate;
			}
			else
			{
				pov.m_HorizontalAxis.Value += rotate;
			}
		}
	}

	public void SetCameraRotateY(float rotate, bool isAbsolute = false)
	{
		if (!(pov == null))
		{
			if (isAbsolute)
			{
				pov.m_VerticalAxis.Value = rotate;
			}
			else
			{
				pov.m_VerticalAxis.Value += rotate;
			}
		}
	}

	public void SetCameraDutch(float dutch)
	{
		cineMachineCamera.m_Lens.Dutch = dutch;
	}

	public void SetCameraControlWithMouse(bool isControl)
	{
		if (pov == null || inputProvider == null)
		{
			return;
		}
		if (isControl)
		{
			if (inputProvider.enabled)
			{
				inputProvider.enabled = false;
			}
			inputProvider.enabled = true;
		}
		else
		{
			inputProvider.enabled = false;
		}
	}

	public void SetFreezePinch(bool s)
	{
		freezePinch = s;
	}

	public void SetPriority(int num)
	{
		cineMachineCamera.Priority = num;
	}

	public virtual void SetEnabled(bool isEnable)
	{
		if (isEnable)
		{
			enable = true;
			UpdateNode();
		}
		else
		{
			cameraState = ECameraState.Close;
		}
		cineMachineCamera.InternalUpdateCameraState(CameraManager.GetMainCameraBrain().DefaultWorldUp, 0f);
		cineMachineCamera.enabled = isEnable;
		if ((bool)colliderProbe)
		{
			colliderProbe.enabled = isEnable;
		}
	}

	public T AddOrGetCameraComponent<T>(object option) where T : CameraComponent, new()
	{
		foreach (CameraComponent cameraComponent in m_cameraComponents)
		{
			if (cameraComponent is T result)
			{
				return result;
			}
		}
		T val = new T();
		val.Init(this, option);
		m_cameraComponents.Add(val);
		return val;
	}

	public T GetCameraComponent<T>() where T : CameraComponent, new()
	{
		foreach (CameraComponent cameraComponent in m_cameraComponents)
		{
			if (cameraComponent is T result)
			{
				return result;
			}
		}
		return null;
	}

	public virtual void ShakeCamera(CameraShakeData shakeData, float time = -1f)
	{
		if (!BattleManager.GetFinalKilled() && !CameraManager.ignoreCameraShake)
		{
			AddOrGetCameraComponent<CameraShakeComponent>(cineMachineCamera).ShakeCamera(shakeData, time);
			if (cameraType != ECameraType.LookAt)
			{
				SetCameraDamping(shakeData.m_dampingTime, reset: false, changeX: false);
			}
		}
	}

	public void StopShakeCamera()
	{
		GetCameraComponent<CameraShakeComponent>()?.StopShake();
	}

	public void SetCameraDamping(float percent, bool reset, bool changeX)
	{
		if (!(transposer == null))
		{
			Vector3 recordedDamping = ((!reset) ? new Vector3(changeX ? (DefaultDamping.x * percent) : transposer.m_XDamping, DefaultDamping.y * percent, DefaultDamping.z * percent) : DefaultDamping);
			if (CameraManager.IsCameraTypeDampingOverridden(cameraType))
			{
				m_recordedDamping = recordedDamping;
				return;
			}
			transposer.m_XDamping = recordedDamping.x;
			transposer.m_YDamping = recordedDamping.y;
			transposer.m_ZDamping = recordedDamping.z;
		}
	}

	public void SetSoftZoneWidth(float percent, bool reset)
	{
		if (!(transposer == null))
		{
			if (reset)
			{
				transposer.m_SoftZoneWidth = DefaultSoftZoneWidth;
				transposer.m_SoftZoneHeight = DefaultSoftZoneHeight;
			}
			else
			{
				transposer.m_SoftZoneWidth = DefaultSoftZoneWidth * percent;
				transposer.m_SoftZoneHeight = DefaultSoftZoneHeight * percent;
			}
		}
	}

	public void SetSoftZoneHeight(float height, bool reset)
	{
		if (!(transposer == null))
		{
			transposer.m_SoftZoneHeight = (reset ? DefaultSoftZoneHeight : height);
		}
	}

	public void SetCameraState(ECameraState state)
	{
		cameraState = state;
	}

	public CinemachinePOV GetPOV()
	{
		return pov;
	}

	public CinemachineFramingTransposer GetTransposer()
	{
		return transposer;
	}

	public CinemachineVirtualCamera GetVirtualCamera()
	{
		return cineMachineCamera;
	}

	public int PlayBehavior(CameraBehaviorComponent.BehaviorEnum type, bool isAbsolute, float target, MyCurve fadeCurve, float time, bool unscaleTime, Action<bool> callback = null)
	{
		return AddOrGetCameraComponent<CameraBehaviorComponent>(null).PlayBehavior(type, isAbsolute, target, fadeCurve, time, unscaleTime, callback);
	}

	public int PlayBehavior(CameraBehaviorComponent.BehaviorEnum type, bool isAbsolute, Vector3 target, MyCurve fadeCurve, float time, bool unscaleTime, Action<bool> callback = null)
	{
		return AddOrGetCameraComponent<CameraBehaviorComponent>(null).PlayBehavior(type, isAbsolute, target, fadeCurve, time, unscaleTime, callback);
	}

	public void ResetBehavior(CameraBehaviorComponent.BehaviorEnum type, MyCurve fadeCurve, float time, bool unscaleTime, Action<bool> callback = null)
	{
		AddOrGetCameraComponent<CameraBehaviorComponent>(null).ResetBehavior(type, fadeCurve, time, unscaleTime, callback);
	}

	public void ResetAllBehavior(MyCurve fadeCurve, float time, bool unscaleTime, Action<bool> callback = null)
	{
		AddOrGetCameraComponent<CameraBehaviorComponent>(null).ResetAllBehavior(fadeCurve, time, unscaleTime, callback);
	}

	public void StopBehavior(CameraBehaviorComponent.BehaviorEnum type, int handle = -1)
	{
		AddOrGetCameraComponent<CameraBehaviorComponent>(null).StopBehavior(type, handle);
	}

	public void StopAllBehavior()
	{
		AddOrGetCameraComponent<CameraBehaviorComponent>(null).StopAllBehavior();
	}

	public void ResetAllBehavior()
	{
		AddOrGetCameraComponent<CameraBehaviorComponent>(null).ResetAllBehavior(BattleConfigManager.Data.interruptResetCurve, (float)BattleConfigManager.Data.interruptResetTime * 0.01f, unscaleTime: true);
	}

	public void CompleteAllBehavior()
	{
		AddOrGetCameraComponent<CameraBehaviorComponent>(null).OnExitAndComplete();
	}

	public virtual void SwitchPlayOffset(Vector3 offset)
	{
		PlayBehavior(CameraBehaviorComponent.BehaviorEnum.EOffset, isAbsolute: true, offset, MyCurve.liner, 0.1f, unscaleTime: false);
	}
}
