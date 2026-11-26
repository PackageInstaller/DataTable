using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Cinemachine;
using Gameplay.Utility.CinemachineExtensions;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.WorldCommonCamera;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

public class WorldCommonCameraTacticsManager : NewCameraTacticsBase
{
	private struct DollyTrackRuntimeConfig
	{
		public int id;

		public float speed;

		public int loop;

		public int immediately;

		public int positionUnits;

		public int autoDolly;

		public string waypoints;
	}

	private Transform m_PendingFollow;

	private Transform m_PendingLookAt;

	public static float DefaultFov = 60f;

	public static float DefaultSight = 3.5f;

	private Transform m_RealFollow;

	private Transform m_RealLookAt;

	private CinemachineCameraShake m_ShakeExtension;

	private VolumeProfile m_VolumeProfile = ScriptableObject.CreateInstance<VolumeProfile>();

	private DepthOfField m_DOFComp;

	private CinemachineBlendDefinition m_DefaultBlend;

	private WorldCameraContext m_Ctx;

	private GameObject m_DollyTrackPathObject;

	public Transform m_Follow
	{
		get
		{
			return m_Ctx?.Follow;
		}
		set
		{
			if (m_Ctx != null)
			{
				m_Ctx.Follow = value;
			}
			m_PendingFollow = value;
		}
	}

	public Transform m_LookAt
	{
		get
		{
			return m_Ctx?.LookAt;
		}
		set
		{
			if (m_Ctx != null)
			{
				m_Ctx.LookAt = value;
			}
			m_PendingLookAt = value;
		}
	}

	public Vector3 CurrentPosition
	{
		get
		{
			if (m_Ctx == null)
			{
				return Vector3.zero;
			}
			return m_Ctx.CurrentPosition;
		}
	}

	public Quaternion CurrentRotation
	{
		get
		{
			if (m_Ctx == null)
			{
				return Quaternion.identity;
			}
			return m_Ctx.CurrentRotation;
		}
	}

	public float CurrentSight => m_Ctx?.CurrentSight ?? DefaultSight;

	public float CurrentFOV => m_Ctx?.CurrentFOV ?? DefaultFov;

	public Transform RealFollow => m_RealFollow;

	public Transform RealLookAt => m_RealLookAt;

	public override void Initialize(GameObject cameraPrefab, GameObject parent, ECameraType type, bool isAutoDispose, bool isSetParent = false)
	{
		CameraComponents.Clear();
		base.Initialize(cameraPrefab, parent, type, isAutoDispose, isSetParent);
		if (m_RealFollow == null)
		{
			m_RealFollow = new GameObject("[WorldCommonCamera-Follow]").transform;
		}
		if (m_RealLookAt == null)
		{
			m_RealLookAt = new GameObject("[WorldCommonCamera-LookAt]").transform;
		}
		cineMachineCamera.Follow = m_RealFollow;
		cineMachineCamera.LookAt = m_RealLookAt;
		m_DefaultBlend = CameraManager.GetMainCameraBrain().m_DefaultBlend;
		DefaultFov = cineMachineCamera.m_Lens.FieldOfView;
		DefaultSight = 3.5f;
		m_ShakeExtension = cineMachineCamera.gameObject.AddComponent<CinemachineCameraShake>();
		m_ShakeExtension.updateNotByTime = true;
		m_ShakeExtension.enabled = false;
		m_DOFComp = m_VolumeProfile.Add<DepthOfField>();
		m_DOFComp.active = false;
		m_DOFComp.mode.overrideState = true;
		m_DOFComp.mode.value = DepthOfFieldMode.Bokeh;
		m_DOFComp.focusDistance.overrideState = true;
		m_DOFComp.focalLength.overrideState = true;
		m_DOFComp.aperture.overrideState = true;
		m_DOFComp.aperture.value = 16f;
		m_Ctx = new WorldCameraContext();
		m_Ctx.Initialize(cineMachineCamera, m_RealFollow, m_RealLookAt);
		m_Ctx.ShakeExtension = m_ShakeExtension;
		m_Ctx.DOFComp = m_DOFComp;
		m_Ctx.VolumeProfile = m_VolumeProfile;
		m_Ctx.DefaultFov = DefaultFov;
		m_Ctx.DefaultSight = DefaultSight;
		if (m_PendingFollow != null)
		{
			m_Ctx.Follow = m_PendingFollow;
		}
		if (m_PendingLookAt != null)
		{
			m_Ctx.LookAt = m_PendingLookAt;
		}
		m_Ctx.OnShakeInfoChanged = (WorldCameraShakeInfo info) =>
		{
			if (cameraType != ECameraType.LookAt)
			{
				SetCameraDamping(info.damping, reset: false, changeX: false);
			}
		};
		m_Ctx.OnShakeComplete = () =>
		{
			if (cameraType != ECameraType.LookAt)
			{
				SetCameraDamping(1f, reset: true, changeX: false);
			}
		};
		m_Ctx.OnFollowBlendComplete = (bool dispatch) =>
		{
			MultiSequenceComponent cameraComponent = GetCameraComponent<MultiSequenceComponent>();
			if ((cameraComponent == null || cameraComponent.Count <= 0) && (!CameraManager.IsBlending & dispatch))
			{
				AzurWorld.WorldCameraMgr.Dispatch(EWorlcCameraEvent.CameraChangeFinished);
			}
		};
		AddOrGetCameraComponent<FollowComponent>(m_Ctx);
		AddOrGetCameraComponent<LookAtComponent>(m_Ctx);
		AddOrGetCameraComponent<FovComponent>(m_Ctx);
		AddOrGetCameraComponent<EffectsComponent>(m_Ctx);
		AddOrGetCameraComponent<MultiSequenceComponent>(m_Ctx).SetHost(this);
		AddOrGetCameraComponent<DollyTrackComponent>(m_Ctx);
	}

	public override void OnReset()
	{
		base.OnReset();
		StopDollyTrack();
		if (m_VolumeProfile != null && m_DOFComp != null)
		{
			m_VolumeProfile.Remove<DepthOfField>();
			m_DOFComp = null;
		}
		ExternalManager.Destroy(m_RealFollow.gameObject);
		ExternalManager.Destroy(m_RealLookAt.gameObject);
	}

	public override void OnSwitchEnter()
	{
		base.OnSwitchEnter();
		AzurWorld.WorldCameraMgr.Dispatch(EWorlcCameraEvent.CameraEnter);
		EntityManager.MainPlayer.GetEntity<PlayerEntity>()?.Transmit(ETransmitType.ReSetDefaultListenerTransformation, null);
		if (m_Ctx != null)
		{
			m_Ctx.CurrentTime = 0f;
		}
	}

	public override void OnSwitchEnterFinish()
	{
		base.OnSwitchEnterFinish();
		CameraManager.SetBrainBlendStyle(m_DefaultBlend.m_Style);
		CameraManager.SetBrainBlendTime(m_DefaultBlend.m_Time);
		AzurWorld.WorldCameraMgr.Dispatch(EWorlcCameraEvent.CameraChangeFinished);
	}

	public override void OnSwitchExit()
	{
		base.OnSwitchExit();
		StopBlend();
	}

	public override void OnSwitchExitFinish()
	{
		base.OnSwitchExitFinish();
		StopDollyTrack();
		if (CameraManager.GetLastTactics() == this)
		{
			StopBlend();
			CameraManager.SetBrainBlendStyle(m_DefaultBlend.m_Style);
			CameraManager.SetBrainBlendTime(m_DefaultBlend.m_Time);
			AzurWorld.WorldCameraMgr.Dispatch(EWorlcCameraEvent.CameraExit);
			if (m_Ctx != null)
			{
				m_Ctx.CurrentTime = 0f;
			}
			GetCameraComponent<EffectsComponent>()?.Clear();
			GetCameraComponent<MultiSequenceComponent>()?.ResetState();
		}
		EntityManager.MainPlayer.GetEntity<PlayerEntity>()?.Transmit(ETransmitType.SetDefaultListenerTransformation, null);
	}

	public override bool CanFlotGunFollow()
	{
		return false;
	}

	public void ChangeFollowTarget(Transform target, Vector3 targetOffset, float distance, float blendTime, CommonArgs ags)
	{
		FollowComponent cameraComponent = GetCameraComponent<FollowComponent>();
		if (cameraComponent == null)
		{
			return;
		}
		ref WorldCameraBlendInfo destination = ref cameraComponent.Destination;
		destination.Clear();
		destination.target = target;
		destination.targetOffset = targetOffset;
		destination.sight = distance;
		destination.duration = blendTime;
		destination.leftTime = blendTime;
		destination.isblending = true;
		destination.PositionCache = destination.Position;
		MultiSequenceComponent cameraComponent2 = GetCameraComponent<MultiSequenceComponent>();
		if (ags.GetValueOrDefault("FromTable", defaultT: false))
		{
			WorldCameraInfo worldCameraInfo = cameraComponent2?.PeekCurrent();
			if (worldCameraInfo != null)
			{
				if (worldCameraInfo.cameraMode == EWorldCameraMode.Free)
				{
					destination.cameraArmDirType = ECameraArmDirType.FixedDirection;
					destination.rotateOffset = worldCameraInfo.cameraRotation;
					if ((bool)destination.target)
					{
						destination.sight = 0.001f;
						destination.target = null;
						destination.targetOffset = worldCameraInfo.cameraPosition;
					}
				}
				else
				{
					destination.cameraArmDirType = worldCameraInfo.cameraArmDirType;
					destination.rotateOffset = worldCameraInfo.cameraDirOffset;
				}
				destination.blendStyle = worldCameraInfo.blendStyle;
			}
			else
			{
				List<ECameraArmDirType> valueOrDefault = ags.GetValueOrDefault("cameraArmDirType", new List<ECameraArmDirType>());
				List<Quaternion> valueOrDefault2 = ags.GetValueOrDefault("cameraArmRotation", new List<Quaternion>());
				List<WorldCameraConst.EBlendStyle> valueOrDefault3 = ags.GetValueOrDefault("BlendStyle", new List<WorldCameraConst.EBlendStyle>());
				destination.cameraArmDirType = ((valueOrDefault.Count > 0) ? valueOrDefault.get_Item(0) : ECameraArmDirType.Current);
				destination.rotateOffset = ((valueOrDefault2.Count > 0) ? valueOrDefault2.get_Item(0) : Quaternion.identity);
				destination.blendStyle = ((valueOrDefault3.Count > 0) ? valueOrDefault3.get_Item(0) : WorldCameraConst.EBlendStyle.EaseInOut);
			}
		}
		else
		{
			destination.cameraArmDirType = ags.GetValueOrDefault("cameraArmDirType", ECameraArmDirType.Current);
			destination.rotateOffset = ags.GetValueOrDefault("cameraArmRotation", Quaternion.identity);
			destination.blendStyle = ags.GetValueOrDefault("BlendStyle", WorldCameraConst.EBlendStyle.EaseInOut);
		}
		Quaternion identity = Quaternion.identity;
		if (destination.cameraArmDirType == ECameraArmDirType.Current)
		{
			identity = CameraManager.mainCamera.transform.rotation;
		}
		else if (destination.cameraArmDirType == ECameraArmDirType.ContinuousCurrent)
		{
			m_RealFollow.rotation = CameraManager.mainCamera.transform.rotation;
		}
		cameraComponent.BeginBlend(identity);
		WorldUpdate(0f);
	}

	public void ChangeLookAtTarget(Transform target, Vector3 targetOffset, float blendTime, CommonArgs ags)
	{
		LookAtComponent cameraComponent = GetCameraComponent<LookAtComponent>();
		if (cameraComponent == null)
		{
			return;
		}
		ref WorldCameraBlendInfo destination = ref cameraComponent.Destination;
		destination.Clear();
		destination.target = target;
		destination.targetOffset = targetOffset;
		destination.duration = blendTime;
		destination.leftTime = blendTime;
		destination.isblending = true;
		destination.PositionCache = destination.Position;
		MultiSequenceComponent cameraComponent2 = GetCameraComponent<MultiSequenceComponent>();
		if (ags.GetValueOrDefault("FromTable", defaultT: false))
		{
			WorldCameraInfo worldCameraInfo = cameraComponent2?.PeekCurrent();
			if (worldCameraInfo != null)
			{
				destination.blendStyle = worldCameraInfo.blendStyle;
				if (worldCameraInfo.cameraMode == EWorldCameraMode.Free && (bool)destination.target)
				{
					destination.target = null;
					destination.targetOffset = worldCameraInfo.cameraPosition + worldCameraInfo.cameraRotation * Vector3.forward;
				}
			}
			else
			{
				List<WorldCameraConst.EBlendStyle> valueOrDefault = ags.GetValueOrDefault("BlendStyle", new List<WorldCameraConst.EBlendStyle>());
				destination.blendStyle = ((valueOrDefault.Count > 0) ? valueOrDefault.get_Item(0) : WorldCameraConst.EBlendStyle.EaseInOut);
			}
		}
		else
		{
			destination.blendStyle = ags.GetValueOrDefault("BlendStyle", WorldCameraConst.EBlendStyle.EaseInOut);
		}
		cameraComponent.BeginBlend();
	}

	public void ChangeFov(float fov, float blendTime = -1f)
	{
		FovComponent cameraComponent = GetCameraComponent<FovComponent>();
		if (cameraComponent != null)
		{
			ref WorldCameraBlendInfo destination = ref cameraComponent.Destination;
			destination.Clear();
			destination.fov = fov;
			destination.duration = blendTime;
			destination.leftTime = blendTime;
			destination.isblending = true;
			cameraComponent.BeginBlend();
		}
	}

	public void ChangeCameraShake(CommonArgs args)
	{
		EffectsComponent cameraComponent = GetCameraComponent<EffectsComponent>();
		if (cameraComponent != null)
		{
			cameraComponent.ClearShake();
			List<float> valueOrDefault = args.GetValueOrDefault("shakeStartTime", new List<float>());
			List<float> valueOrDefault2 = args.GetValueOrDefault("shakeTime", new List<float>());
			List<EWorldCameraShakeType> valueOrDefault3 = args.GetValueOrDefault("shakeType", new List<EWorldCameraShakeType>());
			List<float> valueOrDefault4 = args.GetValueOrDefault("frequency", new List<float>());
			List<float> valueOrDefault5 = args.GetValueOrDefault("shakeRange", new List<float>());
			List<Vector3> valueOrDefault6 = args.GetValueOrDefault("positionShakeRange", new List<Vector3>());
			List<Vector3> valueOrDefault7 = args.GetValueOrDefault("positionFrequency", new List<Vector3>());
			List<Vector3> valueOrDefault8 = args.GetValueOrDefault("rotationShakeRange", new List<Vector3>());
			List<Vector3> valueOrDefault9 = args.GetValueOrDefault("rotationFrequency", new List<Vector3>());
			List<Vector3> valueOrDefault10 = args.GetValueOrDefault("offset", new List<Vector3>());
			List<float> valueOrDefault11 = args.GetValueOrDefault("fadeOut", new List<float>());
			List<float> valueOrDefault12 = args.GetValueOrDefault("damping", new List<float>());
			List<WorldCameraShakeInfo> list = new List<WorldCameraShakeInfo>();
			for (int i = 0; i < valueOrDefault3.Count; i++)
			{
				WorldCameraShakeInfo item = new WorldCameraShakeInfo
				{
					startTime = valueOrDefault.get_Item(i),
					shakeTime = valueOrDefault2.get_Item(i),
					shakeType = valueOrDefault3.get_Item(i),
					frequency = valueOrDefault4.get_Item(i),
					shakeRange = valueOrDefault5.get_Item(i),
					positionShakeRange = valueOrDefault6.get_Item(i),
					positionFrequency = valueOrDefault7.get_Item(i),
					rotationShakeRange = valueOrDefault8.get_Item(i),
					rotationFrequency = valueOrDefault9.get_Item(i),
					offset = valueOrDefault10.get_Item(i),
					fadeOut = valueOrDefault11.get_Item(i),
					damping = valueOrDefault12.get_Item(i),
					battleDecayFactor = 1f
				};
				list.Add(item);
			}
			cameraComponent.SetShakeInfos(list);
		}
	}

	public void SetMultiCameraParams(CommonArgs args)
	{
		MultiSequenceComponent cameraComponent = GetCameraComponent<MultiSequenceComponent>();
		if (cameraComponent == null || !args.GetValueOrDefault("FromTable", defaultT: false))
		{
			return;
		}
		cameraComponent.Clear();
		if (!args.TryGetValue<List<int>>("CameraType", out var value))
		{
			return;
		}
		List<Vector3> valueOrDefault = args.GetValueOrDefault("LookAtOffset", new List<Vector3>());
		List<Vector3> valueOrDefault2 = args.GetValueOrDefault("TargetOffset", new List<Vector3>());
		List<float> valueOrDefault3 = args.GetValueOrDefault("Fov", new List<float>());
		List<float> valueOrDefault4 = args.GetValueOrDefault("Sight", new List<float>());
		int valueOrDefault5 = args.GetValueOrDefault("LookAtTargetMode", 2);
		List<List<float>> valueOrDefault6 = args.GetValueOrDefault("CameraFreeParameters", new List<List<float>>());
		List<ECameraArmDirType> valueOrDefault7 = args.GetValueOrDefault("cameraArmDirType", new List<ECameraArmDirType>());
		List<Quaternion> valueOrDefault8 = args.GetValueOrDefault("cameraArmRotation", new List<Quaternion>());
		List<float> valueOrDefault9 = args.GetValueOrDefault("EnterBlendTime", new List<float>());
		List<float> valueOrDefault10 = args.GetValueOrDefault("ExitBlendTime", new List<float>());
		List<float> valueOrDefault11 = args.GetValueOrDefault("WaitTime", new List<float>());
		List<int> valueOrDefault12 = args.GetValueOrDefault("BlendStyle", new List<int>());
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < value.Count; i++)
		{
			WorldCameraInfo worldCameraInfo = new WorldCameraInfo();
			int cameraMode = value.get_Item(i);
			worldCameraInfo.cameraMode = (EWorldCameraMode)cameraMode;
			if (worldCameraInfo.cameraMode == EWorldCameraMode.SoftLock)
			{
				worldCameraInfo.maxDeflectionAngle = args.GetValueOrDefault("MaxDeflectionAngle", 30f);
			}
			if (worldCameraInfo.cameraMode == EWorldCameraMode.DollyTrack)
			{
				worldCameraInfo.dollyTrackId = args.GetValueOrDefault("dollyTrackId", 0);
			}
			worldCameraInfo.fov = valueOrDefault3.get_Item(i);
			worldCameraInfo.blendInTime = valueOrDefault9.get_Item(i);
			worldCameraInfo.blendOutTime = valueOrDefault10.get_Item(i);
			worldCameraInfo.waitTime = valueOrDefault11.get_Item(i);
			worldCameraInfo.blendStyle = (WorldCameraConst.EBlendStyle)valueOrDefault12.get_Item(i);
			if (worldCameraInfo.cameraMode == EWorldCameraMode.Free)
			{
				List<float> list = valueOrDefault6.get_Item(num);
				worldCameraInfo.cameraPosition = new Vector3(list.get_Item(0), list.get_Item(1), list.get_Item(2));
				worldCameraInfo.cameraRotation = new Quaternion(list.get_Item(3), list.get_Item(4), list.get_Item(5), list.get_Item(6));
				num++;
			}
			else if (worldCameraInfo.cameraMode != EWorldCameraMode.DollyTrack)
			{
				worldCameraInfo.targetOffset = valueOrDefault2.get_Item(num2);
				worldCameraInfo.lookAtOffset = valueOrDefault.get_Item(num2);
				worldCameraInfo.sight = valueOrDefault4.get_Item(num2);
				worldCameraInfo.cameraArmDirType = valueOrDefault7.get_Item(num2);
				worldCameraInfo.cameraDirOffset = valueOrDefault8.get_Item(num2);
				worldCameraInfo.lookAtMode = valueOrDefault5;
				num2++;
			}
			cameraComponent.Enqueue(worldCameraInfo);
		}
	}

	public void ChangeCameraDOF(CommonArgs args)
	{
		EffectsComponent cameraComponent = GetCameraComponent<EffectsComponent>();
		if (cameraComponent != null)
		{
			cameraComponent.ClearDof();
			List<float> valueOrDefault = args.GetValueOrDefault("blurStartTime", new List<float>());
			List<float> valueOrDefault2 = args.GetValueOrDefault("blurTime", new List<float>());
			List<float> valueOrDefault3 = args.GetValueOrDefault("focusDistance", new List<float>());
			List<float> valueOrDefault4 = args.GetValueOrDefault("blurStrength", new List<float>());
			List<WorldCameraDofInfo> list = new List<WorldCameraDofInfo>();
			for (int i = 0; i < valueOrDefault.Count; i++)
			{
				WorldCameraDofInfo worldCameraDofInfo = new WorldCameraDofInfo();
				worldCameraDofInfo.startTime = valueOrDefault.get_Item(i);
				worldCameraDofInfo.blurTime = valueOrDefault2.get_Item(i);
				worldCameraDofInfo.focusDistance = valueOrDefault3.get_Item(i);
				worldCameraDofInfo.blurStrength = valueOrDefault4.get_Item(i);
				list.Add(worldCameraDofInfo);
			}
			cameraComponent.SetDofInfos(list);
		}
	}

	public bool TryApplyCurrentDollyTrack(float blendTime)
	{
		WorldCameraInfo worldCameraInfo = GetCameraComponent<MultiSequenceComponent>()?.PeekCurrent();
		if (worldCameraInfo == null || worldCameraInfo.cameraMode != EWorldCameraMode.DollyTrack)
		{
			return false;
		}
		return ChangeDollyTrack(worldCameraInfo, blendTime);
	}

	public bool ChangeDollyTrack(WorldCameraInfo info, float blendTime)
	{
		if (info == null || info.cameraMode != EWorldCameraMode.DollyTrack)
		{
			return false;
		}
		DollyTrackComponent cameraComponent = GetCameraComponent<DollyTrackComponent>();
		if (cameraComponent == null)
		{
			MJLog.LogError("【关卡相机】 WorldCommonCamera 上没有 DollyTrackComponent", ELogModule.CameraPlay);
			return false;
		}
		if (!TryGetDollyTrackConfig(info.dollyTrackId, out var trackConfig))
		{
			StopDollyTrack();
			return false;
		}
		DollyTrackPath dollyTrackPath = CreateDollyTrackPath(trackConfig);
		if (dollyTrackPath == null)
		{
			StopDollyTrack();
			return false;
		}
		StopBlend();
		cameraComponent.SetEnable(trackConfig.immediately != 0);
		cameraComponent.Bind(dollyTrackPath);
		cameraComponent.SetPositionUnits(ToDollyPositionUnits(trackConfig.positionUnits));
		cameraComponent.SetPathOffset(Vector3.zero);
		cameraComponent.SetDamping(0f, 0f, 0f);
		cameraComponent.SetAutoDolly(new CinemachineTrackedDolly.AutoDolly
		{
			m_Enabled = (trackConfig.autoDolly != 0)
		});
		cameraComponent.SetPathPosition(0f);
		cameraComponent.SetSpeed(trackConfig.speed);
		ChangeFov(info.fov, blendTime);
		if (blendTime > 0f)
		{
			CameraManager.SetBrainBlendStyle(WorldCameraConst.ToCinemachineBlendType(info.blendStyle));
			CameraManager.SetBrainBlendTime(blendTime);
		}
		else
		{
			CameraManager.SetBrainBlendStyle(CinemachineBlendDefinition.Style.Cut);
		}
		SetEnabled(isEnable: true);
		return true;
	}

	public void StopDollyTrack()
	{
		DollyTrackComponent cameraComponent = GetCameraComponent<DollyTrackComponent>();
		if (cameraComponent != null)
		{
			cameraComponent.StopTransition();
			cameraComponent.SetSpeed(0f);
			cameraComponent.SetEnable(isEnable: false);
		}
		ReleaseDollyTrackPath();
	}

	private bool TryGetDollyTrackConfig(int dollyTrackId, out DollyTrackRuntimeConfig trackConfig)
	{
		trackConfig = default;
		if (dollyTrackId <= 0)
		{
			return false;
		}
		TDWorldDollyTrack data = TDBaseTable<TDWorldDollyTrackTable, TDWorldDollyTrack, int>.GetData(dollyTrackId, showErrorTips: false);
		if (data.rowOffset <= 0)
		{
			MJLog.LogError("【关卡相机】 world_dolly_track 表不存在 id={0} 的配置", dollyTrackId, ELogModule.CameraPlay);
			return false;
		}
		trackConfig = new DollyTrackRuntimeConfig
		{
			id = data.id,
			speed = data.speed,
			loop = data.loop,
			immediately = data.immediately,
			positionUnits = data.positionUnits,
			autoDolly = data.autoDolly,
			waypoints = data.waypoints
		};
		return true;
	}

	private DollyTrackPath CreateDollyTrackPath(DollyTrackRuntimeConfig trackConfig)
	{
		List<List<float>> retList = null;
		trackConfig.waypoints.ToListList(ref retList);
		if (retList == null || retList.Count < 2)
		{
			MJLog.LogError("【关卡相机】 world_dolly_track id={0} 至少需要 2 个路径点", trackConfig.id, ELogModule.CameraPlay);
			return null;
		}
		ReleaseDollyTrackPath();
		m_DollyTrackPathObject = new GameObject($"[WorldCommonCamera-DollyTrack-{trackConfig.id}]")
		{
			hideFlags = HideFlags.DontSave
		};
		m_DollyTrackPathObject.transform.Reset(m_Follow);
		DollyTrackPath dollyTrackPath = m_DollyTrackPathObject.AddComponent<DollyTrackPath>();
		dollyTrackPath.m_Looped = trackConfig.loop != 0;
		dollyTrackPath.m_Waypoints = new DollyTrackPath.Waypoint[retList.Count];
		for (int i = 0; i < retList.Count; i++)
		{
			List<float> list = retList.get_Item(i);
			dollyTrackPath.m_Waypoints[i] = new DollyTrackPath.Waypoint
			{
				position = new Vector3(GetDollyPointValue(list, 0), GetDollyPointValue(list, 1), GetDollyPointValue(list, 2)),
				roll = GetDollyPointValue(list, 3),
				lookAtPos = new Vector3(GetDollyPointValue(list, 4), GetDollyPointValue(list, 5), GetDollyPointValue(list, 6)),
				speed = ((list != null && list.Count > 7) ? GetDollyPointValue(list, 7) : 1f),
				lookAtSmooth = ((list != null && list.Count > 8) ? GetDollyPointValue(list, 8) : 0.1f)
			};
		}
		dollyTrackPath.InvalidateDistanceCache();
		return dollyTrackPath;
	}

	private void ReleaseDollyTrackPath()
	{
		if (!(m_DollyTrackPathObject == null))
		{
			UnityEngine.Object.Destroy(m_DollyTrackPathObject);
			m_DollyTrackPathObject = null;
		}
	}

	private static float GetDollyPointValue(List<float> point, int index)
	{
		if (point == null || index >= point.Count)
		{
			return 0f;
		}
		return point.get_Item(index);
	}

	private static CinemachinePathBase.PositionUnits ToDollyPositionUnits(int value)
	{
		if (!Enum.IsDefined(typeof(CinemachinePathBase.PositionUnits), value))
		{
			return CinemachinePathBase.PositionUnits.PathUnits;
		}
		return (CinemachinePathBase.PositionUnits)value;
	}

	public void StopBlend(bool applyToDestination = false, EWorldCameraProperty property = EWorldCameraProperty.All)
	{
		if ((property & EWorldCameraProperty.Follow) != 0)
		{
			GetCameraComponent<FollowComponent>()?.Complete(applyToDestination);
		}
		if ((property & EWorldCameraProperty.LookAt) != 0)
		{
			GetCameraComponent<LookAtComponent>()?.Complete(applyToDestination);
		}
		if ((property & EWorldCameraProperty.Fov) != 0)
		{
			GetCameraComponent<FovComponent>()?.Complete(applyToDestination);
		}
		if (!m_Ctx.TrackOverride)
		{
			m_Ctx.CurrentRotation = m_Ctx.RealLookAt.rotation;
			m_Ctx.CurrentPosition = m_Ctx.RealFollow.position - m_Ctx.RealFollow.forward * m_Ctx.CurrentSight;
		}
	}

	public void ClearCameraQueue()
	{
		GetCameraComponent<MultiSequenceComponent>()?.Clear();
	}

	public bool TryGoToNextCamera()
	{
		return GetCameraComponent<MultiSequenceComponent>()?.TryGoToNext() ?? false;
	}

	public void ClearShakeInfo()
	{
		GetCameraComponent<EffectsComponent>()?.ClearShake();
	}

	public void SetShakeInfo(WorldCameraShakeInfo info)
	{
		GetCameraComponent<EffectsComponent>()?.SetShakeInfo(info);
	}

	public void SetShakeInfo(List<WorldCameraShakeInfo> infos)
	{
		GetCameraComponent<EffectsComponent>()?.SetShakeInfos(infos);
	}

	public void ClearDOFInfo()
	{
		GetCameraComponent<EffectsComponent>()?.ClearDof();
	}

	public void SetDOFInfo(WorldCameraDofInfo info)
	{
		GetCameraComponent<EffectsComponent>()?.SetDofInfo(info);
	}

	public void SetDOFInfo(List<WorldCameraDofInfo> infos)
	{
		GetCameraComponent<EffectsComponent>()?.SetDofInfos(infos);
	}

	public void WorldUpdate(float dtime)
	{
		if (m_Ctx != null)
		{
			m_Ctx.Enable = enable;
			FollowComponent cameraComponent = GetCameraComponent<FollowComponent>();
			LookAtComponent cameraComponent2 = GetCameraComponent<LookAtComponent>();
			bool trackOverride = m_Ctx.TrackOverride;
			if (!trackOverride || (cameraComponent != null && cameraComponent.IsBlending))
			{
				cameraComponent?.WorldUpdate(dtime);
			}
			if (!trackOverride || (cameraComponent2 != null && cameraComponent2.IsBlending))
			{
				cameraComponent2?.WorldUpdate(dtime);
			}
			GetCameraComponent<FovComponent>()?.WorldUpdate(dtime);
			GetCameraComponent<DollyTrackComponent>()?.WorldUpdate(dtime);
			if (!m_Ctx.TrackOverride)
			{
				m_Ctx.CurrentRotation = m_Ctx.RealLookAt.rotation;
				m_Ctx.CurrentPosition = m_Ctx.RealFollow.position - m_Ctx.RealFollow.forward * m_Ctx.CurrentSight;
			}
			GetCameraComponent<EffectsComponent>()?.WorldUpdate(dtime);
			GetCameraComponent<MultiSequenceComponent>()?.WorldUpdate(dtime);
			m_Ctx.CurrentTime += dtime;
		}
	}
}
