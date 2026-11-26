using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.Task;
using Azur.Gameplay.WorldElapse;
using Cinemachine;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Tools.TimelineExtensions;
using Lens.Gameplay.World;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Modules.Azur;

public class WorldCameraManager : BasePlay<EWorlcCameraEvent>
{
	private struct SoftLockDispatchSnapshot
	{
		public int cfgId;

		public Transform lookAtTarget;

		public Transform followTarget;

		public SoftLockCameraTacticsManager.EFollowTargetType followTargetType;

		public float autoExitDuration;

		public float exitBlendTime;

		public bool isForbidInput;
	}

	private const string PATH_CAMERA = "Program/Camera/pre_worldCommonVirtualCamera.prefab";

	private WorldCommonCameraTacticsManager m_CameraTactics;

	private readonly Dictionary<ECameraType, NewCameraTacticsBase> m_ModeStrategies = new Dictionary<ECameraType, NewCameraTacticsBase>();

	private bool m_StartCameraSwitch;

	private Action WorldCameraExitHandle;

	private int m_ActiveWorldCameraConfigId;

	private Action WorldCameraSwitchEndHandle;

	private CinemachineBlendDefinition m_ExitBlend;

	private bool m_HasExitBlendOverride;

	private int m_PausedModeStrategyId = -1;

	private WorldCameraAnimTacticsManager m_CameraAnimTactics;

	private GameObject m_ArtCameraAnimGo;

	private AzurTimelineHandler m_ArtCameraAnimHandler;

	private int m_TimelineIdGenerator;

	private readonly Dictionary<int, AzurTimelineWrapper> m_CameraAnimTimelines = new Dictionary<int, AzurTimelineWrapper>();

	private readonly List<AzurTimelineWrapper> m_DoneCameraAnimTimelines = new List<AzurTimelineWrapper>();

	private Action CameraAnimExitHandle;

	private readonly TaskCameraGazeEndContext m_TaskCameraGazeEnd = new TaskCameraGazeEndContext();

	private TaskWorldCameraGazeTacticsManager m_TaskCameraGazeTactics;

	private bool m_TaskCameraGazeInputLocked;

	private bool m_IgnoringGazeSwitchExit;

	private bool m_TaskCameraGazeMainControlListening;

	private SoftLockDispatchSnapshot m_SoftLockSnapshot;

	private bool m_HasSoftLockSnapshot;

	private bool m_SoftLockRangeInputForbidden;

	private int m_CameraAutoExitTimerId;

	public bool IsCameraAutoExitTimerActive => m_CameraAutoExitTimerId != 0;

	public void ExitPuzzleCamera(float blendTime = -1f, Action completed = null, int configId = 0)
	{
		if (!CanExitWorldCameraConfig(configId))
		{
			completed?.Invoke();
			return;
		}
		if (!IsCurrentWorldCamera())
		{
			m_CameraTactics.SetEnabled(isEnable: false);
			ClearActiveWorldCameraConfigId();
			completed?.Invoke();
			return;
		}
		if (AzurWorld.mountMgr.IsRidingAnyMount())
		{
			RiderCameraTacticsManager.EnterRideCamera();
		}
		ExitCamera(blendTime, completed, WorldCameraConst.EBlendStyle.EaseInOut, configId);
	}

	protected override void OnCreate()
	{
		base.OnCreate();
		GameObject cinemachineCameraPrefab = PrefabManager.Instance.Instantiate("Program/Camera/pre_worldCommonVirtualCamera.prefab", EAssetOperationModule.World);
		m_CameraTactics = CameraManager.CreateWorldCommonTactics(cinemachineCameraPrefab);
		m_CameraTactics.SetPriority(1);
		m_CameraTactics.SetEnabled(isEnable: false);
		GameObject gameObject = PrefabManager.Instance.Instantiate("Program/Camera/pre_worldCommonVirtualCamera.prefab", EAssetOperationModule.World);
		gameObject.name += "_CameraAnim";
		m_CameraAnimTactics = CameraManager.CreateWorldCameraAnimTactics(gameObject);
		m_CameraAnimTactics.SetPriority(2);
		m_CameraAnimTactics.SetEnabled(isEnable: false);
		RegisterEvent(EWorlcCameraEvent.CameraExit, OnCameraExit);
		RegisterEvent(EWorlcCameraEvent.CameraChangeFinished, OnCameraSwitchEnd);
		CameraManager.RegisterBlendOverrideResolver(TryResolveExitBlendOverride);
		UpdateSource.RemoveLateUpdateEventHandler(OnMonoLateUpdate);
		UpdateSource.AddLateUpdateEventHandler(OnMonoLateUpdate, "WorldCamera");
		RegisterTaskCameraGazeReconnectListener();
		RegisterSoftLockRangeEvent();
	}

	protected override void OnDispose()
	{
		CameraManager.UnregisterBlendOverrideResolver(TryResolveExitBlendOverride);
		DisposeCameraAnimTimelines();
		m_CameraTactics.SetEnabled(isEnable: false);
		CameraManager.RemoveTacticsWithType(ECameraType.WorldCommon);
		m_CameraTactics = null;
		foreach (KeyValuePair<ECameraType, NewCameraTacticsBase> modeStrategy in m_ModeStrategies)
		{
			modeStrategy.Value.SetEnabled(isEnable: false);
			CameraManager.RemoveTacticsWithType(modeStrategy.Key);
		}
		m_ModeStrategies.Clear();
		m_CameraAnimTactics.SetEnabled(isEnable: false);
		CameraManager.RemoveTacticsWithType(ECameraType.WorldCameraAnim);
		m_CameraAnimTactics = null;
		m_StartCameraSwitch = false;
		m_PausedModeStrategyId = -1;
		m_HasExitBlendOverride = false;
		ClearActiveWorldCameraConfigId();
		WorldCameraExitHandle = null;
		WorldCameraSwitchEndHandle = null;
		UnregisterEvent(EWorlcCameraEvent.CameraExit, OnCameraExit);
		UnregisterEvent(EWorlcCameraEvent.CameraChangeFinished, OnCameraSwitchEnd);
		UnregisterTaskCameraGazeReconnectListener();
		UnregisterSoftLockRangeEvent();
		ClearSoftLockSnapshot();
		StopCameraAutoExitTimer();
		RestoreSoftLockRangeInputIfArmed();
		RestoreInputAfterCameraAutoExit();
		DisposeTaskCameraGaze(destroyTactics: true);
		UpdateSource.RemoveLateUpdateEventHandler(OnMonoLateUpdate);
		base.OnDispose();
	}

	private void OnMonoLateUpdate()
	{
		if (!TimeManager.pause)
		{
			float num = TimeManager.globalDeltaTime * TimeManager.cameraTimeFactor;
			m_CameraTactics?.WorldUpdate(num);
			m_CameraAnimTactics?.WorldUpdate(num);
			TickTaskCameraGazeState();
			TickCameraAnimTimelines(TimeManager.globalDeltaTime);
		}
	}

	public void ChangeToCamera(Transform target, int cfgId, float blendTime, Action cb = null, CommonArgs args = null, float autoExitDuration = 0f, float exitBlendTime = -1f)
	{
		StopCameraAutoExitTimer();
		RestoreSoftLockRangeInputIfArmed();
		if (args == null)
		{
			args = ClassManager.Get<CommonArgs>();
		}
		TDWorldCamera data = TDBaseTable<TDWorldCameraTable, TDWorldCamera, int>.GetData(cfgId);
		if (data == null)
		{
			cb?.Invoke();
			return;
		}
		SetActiveWorldCameraConfigId(cfgId);
		List<Vector3> result = new List<Vector3>();
		data.targetOffset.ToListVec3(ref result);
		List<Vector3> result2 = new List<Vector3>();
		data.lookAtOffset.ToListVec3(ref result2);
		List<ECameraArmDirType> list = new List<ECameraArmDirType>(data.cameraDirType.Count);
		foreach (int item in data.cameraDirType)
		{
			list.Add((ECameraArmDirType)item);
		}
		List<Vector3> result3 = new List<Vector3>();
		data.cameraDirOffset.ToListVec3(ref result3);
		List<Quaternion> list2 = new List<Quaternion>(result3.Count);
		foreach (Vector3 item2 in result3)
		{
			list2.Add(Quaternion.Euler(item2));
		}
		List<float> sight = data.sight;
		List<float> fov = data.fov;
		List<float> enterBlendTime = data.enterBlendTime;
		List<float> exitBlendTime2 = data.exitBlendTime;
		List<float> waitTime = data.waitTime;
		List<int> blendStyle = data.blendStyle;
		List<int> cameraType = data.cameraType;
		int lookAtTargetMode = data.lookAtTargetMode;
		int dollyTrackId = data.dollyTrackId;
		List<EWorldCameraShakeType> list3 = new List<EWorldCameraShakeType>(data.shakeType.Count);
		foreach (int item3 in data.shakeType)
		{
			list3.Add((EWorldCameraShakeType)item3);
		}
		List<float> shakeStartTime = data.shakeStartTime;
		List<float> shakeTime = data.shakeTime;
		List<float> shakeRange = data.shakeRange;
		List<float> frequency = data.frequency;
		List<Vector3> value = convertListListFloat(data.GetPositionShakeRange());
		List<Vector3> value2 = convertListListFloat(data.GetPositionFrequency());
		List<Vector3> value3 = convertListListFloat(data.GetRotationShakeRange());
		List<Vector3> value4 = convertListListFloat(data.GetRotationFrequency());
		List<Vector3> value5 = convertListListFloat(data.GetOffset());
		List<float> fadeOut = data.fadeOut;
		List<float> damping = data.damping;
		List<float> blurStartTime = data.blurStartTime;
		List<float> blurTime = data.blurTime;
		List<float> focusDistance = data.focusDistance;
		List<float> blurStrength = data.blurStrength;
		List<List<float>> retList = new List<List<float>>();
		data.cameraFreeParameters.ToListList(ref retList);
		args.SetValue("FromTable", value: true);
		args.SetValue("CameraType", cameraType);
		args.SetValue("AutoExitDuration", autoExitDuration);
		args.SetValue("AutoExitBlendTime", exitBlendTime);
		args.SetValue("Fov", fov);
		if (cameraType.Count > 0 && TryRouteToModeStrategy((EWorldCameraMode)cameraType.get_Item(0), target, blendTime, cb, args))
		{
			args.Free();
			return;
		}
		args.SetValue("CameraFreeParameters", retList);
		args.SetValue("LookAtTargetMode", lookAtTargetMode);
		args.SetValue("LookAtOffset", result2);
		args.SetValue("TargetOffset", result);
		args.SetValue("cameraArmDirType", list);
		args.SetValue("cameraArmRotation", list2);
		args.SetValue("Sight", sight);
		args.SetValue("EnterBlendTime", enterBlendTime);
		args.SetValue("ExitBlendTime", exitBlendTime2);
		args.SetValue("WaitTime", waitTime);
		args.SetValue("BlendStyle", blendStyle);
		args.SetValue("shakeStartTime", shakeStartTime);
		args.SetValue("shakeTime", shakeTime);
		args.SetValue("shakeType", list3);
		args.SetValue("frequency", frequency);
		args.SetValue("shakeRange", shakeRange);
		args.SetValue("positionShakeRange", value);
		args.SetValue("positionFrequency", value2);
		args.SetValue("rotationShakeRange", value3);
		args.SetValue("rotationFrequency", value4);
		args.SetValue("offset", value5);
		args.SetValue("fadeOut", fadeOut);
		args.SetValue("damping", damping);
		args.SetValue("blurStartTime", blurStartTime);
		args.SetValue("blurTime", blurTime);
		args.SetValue("focusDistance", focusDistance);
		args.SetValue("blurStrength", blurStrength);
		args.SetValue("dollyTrackId", dollyTrackId);
		ChangeToCamera(target, (result.Count == 0) ? default(Vector3) : result.First(), (sight.Count == 0) ? 0f : sight.First(), blendTime, cb, args);
		StartCameraAutoExitTimer(autoExitDuration, exitBlendTime, checkSoftLockSession: false);
		args.Free();
		static List<Vector3> convertListListFloat(List<List<float>> list5)
		{
			List<Vector3> list4 = new List<Vector3>();
			foreach (List<float> item4 in list5)
			{
				list4.Add(new Vector3(item4.get_Item(0), item4.get_Item(1), item4.get_Item(2)));
			}
			return list4;
		}
	}

	public bool IsSoftLockCamera(int cfgId)
	{
		TDWorldCamera data = TDBaseTable<TDWorldCameraTable, TDWorldCamera, int>.GetData(cfgId);
		if (data == null)
		{
			return false;
		}
		List<int> cameraType = data.cameraType;
		if (cameraType != null && cameraType.Count > 0)
		{
			return cameraType.get_Item(0) == 2;
		}
		return false;
	}

	public void ChangeToCamera(int cfgId, Transform lookAtTarget, Action cb = null)
	{
		ChangeToCamera(cfgId, EntityManager.ControllingEntity?.entity?.transform?.GetRawTransform(), lookAtTarget, SoftLockCameraTacticsManager.EFollowTargetType.MainControl, cb);
	}

	public void ChangeToCamera(int cfgId, Transform followTarget, Transform lookAtTarget, SoftLockCameraTacticsManager.EFollowTargetType followTargetType, Action cb = null, float autoExitDuration = 0f, float exitBlendTime = -1f, WorldCameraConst.EBlendStyle blendStyle = WorldCameraConst.EBlendStyle.EaseInOut, bool isForbidInput = false)
	{
		StopCameraAutoExitTimer();
		RestoreSoftLockRangeInputIfArmed();
		if (followTarget == null && followTargetType == SoftLockCameraTacticsManager.EFollowTargetType.MainControl)
		{
			followTarget = EntityManager.ControllingEntity?.entity?.transform?.GetRawTransform();
		}
		if (followTarget == null)
		{
			cb?.Invoke();
			return;
		}
		if (lookAtTarget == null)
		{
			lookAtTarget = followTarget;
		}
		float blendTime = 1f;
		float defaultVal = 30f;
		float num = 0f;
		Vector3 item = Vector3.zero;
		TDWorldCamera data = TDBaseTable<TDWorldCameraTable, TDWorldCamera, int>.GetData(cfgId);
		if (data == null)
		{
			cb?.Invoke();
			return;
		}
		if (data.enterBlendTime != null && data.enterBlendTime.Count > 0)
		{
			blendTime = data.enterBlendTime.get_Item(0);
		}
		if (data.fov != null && data.fov.Count > 0)
		{
			num = data.fov.get_Item(0);
		}
		List<Vector3> result = new List<Vector3>();
		data.targetOffset.ToListVec3(ref result);
		if (result != null && result.Count > 0)
		{
			item = result.get_Item(0);
		}
		List<List<float>> retList = new List<List<float>>();
		data.cameraFreeParameters.ToListList(ref retList);
		defaultVal = GetSoftLockMaxDeflection(data.cameraType, retList, defaultVal);
		SetActiveWorldCameraConfigId(cfgId);
		UpdateSoftLockSnapshot(cfgId, followTarget, lookAtTarget, followTargetType, autoExitDuration, exitBlendTime, isForbidInput);
		SoftLockCameraTacticsManager softLockCameraTacticsManager = CameraManager.GetTactics(ECameraType.SoftLock) as SoftLockCameraTacticsManager;
		if (CameraManager.IsCurrentCamera(ECameraType.SoftLock) && softLockCameraTacticsManager != null && softLockCameraTacticsManager.cineMachineCamera != null && softLockCameraTacticsManager.cineMachineCamera.enabled)
		{
			softLockCameraTacticsManager.SetFollowTarget(followTarget, followTargetType);
			if (num > 0f)
			{
				softLockCameraTacticsManager.SetCameraFov(num);
			}
			SwitchSoftLockTarget(lookAtTarget, defaultVal, blendTime, blendStyle);
			StartCameraAutoExitTimer(autoExitDuration, exitBlendTime, checkSoftLockSession: true);
			cb?.Invoke();
		}
		else
		{
			CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
			commonArgs.SetValue("Fov", new List<float> { num });
			commonArgs.SetValue("LookAt", lookAtTarget);
			commonArgs.SetValue("MaxDeflectionAngle", defaultVal);
			commonArgs.SetValue("TargetOffset", new List<Vector3> { item });
			commonArgs.SetValue("AutoExitDuration", autoExitDuration);
			commonArgs.SetValue("AutoExitBlendTime", exitBlendTime);
			TryRouteToModeStrategy(EWorldCameraMode.SoftLock, followTarget, blendTime, cb, commonArgs, followTargetType, blendStyle);
			commonArgs.Free();
		}
	}

	public void SwitchSoftLockTarget(Transform lookAtTarget, float maxDeflectionAngle, float blendTime, WorldCameraConst.EBlendStyle blendStyle = WorldCameraConst.EBlendStyle.Linear)
	{
		if (CameraManager.GetTactics(ECameraType.SoftLock) is SoftLockCameraTacticsManager softLockCameraTacticsManager)
		{
			if (lookAtTarget == null)
			{
				lookAtTarget = EntityManager.ControllingEntity?.entity?.transform?.GetRawTransform();
			}
			softLockCameraTacticsManager.SwitchSoftLockTarget(lookAtTarget, maxDeflectionAngle, blendTime, WorldCameraConst.ToCinemachineBlendType(blendStyle));
		}
	}

	public void SetSoftLockTargetOffset(Vector3 targetOffset)
	{
		(CameraManager.GetTactics(ECameraType.SoftLock) as SoftLockCameraTacticsManager)?.SetTargetOffset(targetOffset);
	}

	private float GetSoftLockMaxDeflection(List<int> camTypes, List<List<float>> freeParams, float defaultVal)
	{
		if (camTypes == null || freeParams == null)
		{
			return defaultVal;
		}
		int num = 0;
		for (int i = 0; i < camTypes.Count; i++)
		{
			switch ((EWorldCameraMode)camTypes.get_Item(i))
			{
			case EWorldCameraMode.SoftLock:
				if (num < freeParams.Count && freeParams.get_Item(num) != null && freeParams.get_Item(num).Count > 0)
				{
					return freeParams.get_Item(num).get_Item(0);
				}
				return defaultVal;
			case EWorldCameraMode.Free:
				num++;
				break;
			}
		}
		return defaultVal;
	}

	public void ChangeToCamera(Transform followTarget, Transform lookAtTarget, float blendTime, float maxDeflectionAngle, float fov, Vector3 targetOffset, Action cb = null)
	{
		if (followTarget == null)
		{
			cb?.Invoke();
			return;
		}
		if (lookAtTarget == null)
		{
			lookAtTarget = followTarget;
		}
		CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
		commonArgs.SetValue("LookAt", lookAtTarget);
		commonArgs.SetValue("MaxDeflectionAngle", maxDeflectionAngle);
		commonArgs.SetValue("TargetOffset", new List<Vector3> { targetOffset });
		if (fov > 0f)
		{
			commonArgs.SetValue("Fov", new List<float> { fov });
		}
		TryRouteToModeStrategy(EWorldCameraMode.SoftLock, followTarget, blendTime, cb, commonArgs);
		commonArgs.Free();
	}

	public void ChangeToCamera(Transform target, Vector3 DstPos, Quaternion DstRotation, float blendTime = -1f, float fov = 0f, Action cb = null)
	{
		Vector3 toDirection = target.position - DstPos;
		Vector3 position = DstPos + DstRotation * Vector3.forward;
		Vector3 value = target.InverseTransformPoint(position);
		CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
		commonArgs.SetValue("cameraArmDirType", ECameraArmDirType.FixedDirection);
		commonArgs.SetValue("cameraArmRotation", Quaternion.FromToRotation(Vector3.forward, toDirection));
		commonArgs.SetValue("LookAtOffset", value);
		if (fov != 0f)
		{
			commonArgs.SetValue("Fov", fov);
		}
		ChangeToCamera(target, Vector3.zero, toDirection.magnitude, blendTime, cb, commonArgs);
		commonArgs.Free();
	}

	public void ChangeToCamera(Transform target, Vector3 targetOffset, float distance, float blendTime, Action cb, CommonArgs ags)
	{
		bool valueOrDefault = ags.GetValueOrDefault("FromTable", defaultT: false);
		List<int> value = null;
		if (ags.TryGetValue<List<int>>("CameraType", out value) && value.Count > 0 && TryRouteToModeStrategy((EWorldCameraMode)value.get_Item(0), target, blendTime, cb, ags))
		{
			return;
		}
		m_CameraTactics.StopBlend();
		Transform value2 = null;
		Vector3 value3 = Vector3.zero;
		if (!ags.TryGetValue<Transform>("LookAt", out value2) || value2 == null)
		{
			value2 = target;
			if (!ags.TryGetValue<Vector3>("LookAtOffset", out value3))
			{
				value3 = targetOffset;
			}
		}
		else if (!valueOrDefault)
		{
			if (ags.TryGetValue<Vector3>("LookAtOffset", out value3))
			{
				value3 = ags.GetValueOrDefault("LookAtOffset", Vector3.zero);
			}
		}
		else
		{
			List<Vector3> value4 = new List<Vector3>();
			if (ags.TryGetValue<List<Vector3>>("LookAtOffset", out value4) && value4.Count > 0)
			{
				value3 = value4.First();
			}
		}
		int value5 = 0;
		if (ags.TryGetValue<int>("LookAtTargetMode", out value5))
		{
			switch (value5)
			{
			case 1:
				value2 = EntityManager.ControllingEntity?.entity?.transform?.GetRawTransform();
				if (!ags.TryGetValue<Vector3>("LookAtOffset", out value3))
				{
					value3 = targetOffset;
				}
				break;
			case 2:
				value2 = target;
				break;
			}
		}
		WorldCameraConst.EBlendStyle style = WorldCameraConst.EBlendStyle.EaseInOut;
		float fov = WorldCommonCameraTacticsManager.DefaultFov;
		if (!valueOrDefault)
		{
			style = ags.GetValueOrDefault("BlendStyle", WorldCameraConst.EBlendStyle.EaseInOut);
			fov = ags.GetValueOrDefault("Fov", WorldCommonCameraTacticsManager.DefaultFov);
		}
		else
		{
			List<int> value6 = new List<int>();
			List<float> value7 = new List<float>();
			if (ags.TryGetValue<List<int>>("BlendStyle", out value6) && value6.Count > 0)
			{
				style = (WorldCameraConst.EBlendStyle)value6.First();
			}
			if (ags.TryGetValue<List<float>>("Fov", out value7) && value7.Count > 0)
			{
				fov = value7.First();
			}
		}
		WorldCameraSwitchEndHandle = (Action)Delegate.Combine(WorldCameraSwitchEndHandle, cb);
		m_StartCameraSwitch = true;
		bool flag = blendTime <= 0f;
		if (flag)
		{
			style = WorldCameraConst.EBlendStyle.CutIn;
		}
		List<int> value8 = null;
		if (ags.TryGetValue<List<int>>("CameraType", out value8) && ((value8.Count > 1) & flag))
		{
			blendTime = 0.001f;
		}
		bool num = value8 != null && value8.Count > 0 && value8.get_Item(0) == 3;
		bool flag2 = IsCurrentWorldCamera();
		m_CameraTactics.SetMultiCameraParams(ags);
		m_CameraTactics.m_Follow = target;
		m_CameraTactics.m_LookAt = value2;
		if (num)
		{
			if (!m_CameraTactics.TryApplyCurrentDollyTrack(blendTime))
			{
				m_StartCameraSwitch = false;
				WorldCameraSwitchEndHandle = (Action)Delegate.Remove(WorldCameraSwitchEndHandle, cb);
				cb?.Invoke();
			}
			m_CameraTactics.ChangeCameraShake(ags);
			m_CameraTactics.ChangeCameraDOF(ags);
			if (flag2)
			{
				Dispatch(EWorlcCameraEvent.CameraChangeFinished);
			}
			return;
		}
		m_CameraTactics.StopDollyTrack();
		m_CameraTactics.ChangeFollowTarget(target, targetOffset, distance, blendTime, ags);
		m_CameraTactics.ChangeLookAtTarget(value2, value3, blendTime, ags);
		m_CameraTactics.ChangeFov(fov, blendTime);
		m_CameraTactics.ChangeCameraShake(ags);
		m_CameraTactics.ChangeCameraDOF(ags);
		if (!IsCurrentWorldCamera())
		{
			if (!flag)
			{
				CameraManager.SetBrainBlendStyle(WorldCameraConst.ToCinemachineBlendType(style));
				CameraManager.SetBrainBlendTime(blendTime);
			}
			else
			{
				CameraManager.SetBrainBlendStyle(CinemachineBlendDefinition.Style.Cut);
			}
			m_CameraTactics.StopBlend(applyToDestination: true);
			m_HasExitBlendOverride = false;
			m_CameraTactics.SetEnabled(isEnable: true);
		}
	}

	public void ExitCamera(float blendTime = -1f, Action cb = null, WorldCameraConst.EBlendStyle blendStyle = WorldCameraConst.EBlendStyle.EaseInOut, int configId = 0)
	{
		if (!CanExitWorldCameraConfig(configId))
		{
			cb?.Invoke();
			return;
		}
		StopCameraAutoExitTimer();
		RestoreSoftLockRangeInputIfArmed();
		if (TryExitModeStrategy(blendTime, cb, blendStyle))
		{
			ClearActiveWorldCameraConfigId();
			return;
		}
		if (!IsCurrentWorldCamera())
		{
			m_HasExitBlendOverride = false;
			cb?.Invoke();
		}
		else
		{
			WorldCameraExitHandle = (Action)Delegate.Combine(WorldCameraExitHandle, cb);
			m_ExitBlend = new CinemachineBlendDefinition((blendTime > 0f) ? WorldCameraConst.ToCinemachineBlendType(blendStyle) : CinemachineBlendDefinition.Style.Cut, (blendTime > 0f) ? blendTime : 0f);
			m_HasExitBlendOverride = true;
		}
		m_CameraTactics.SetEnabled(isEnable: false);
		ClearActiveWorldCameraConfigId();
	}

	private void SetActiveWorldCameraConfigId(int configId)
	{
		m_ActiveWorldCameraConfigId = configId;
	}

	private void ClearActiveWorldCameraConfigId()
	{
		m_ActiveWorldCameraConfigId = 0;
	}

	private bool CanExitWorldCameraConfig(int configId)
	{
		if (configId <= 0 || m_ActiveWorldCameraConfigId <= 0)
		{
			return true;
		}
		return configId == m_ActiveWorldCameraConfigId;
	}

	public void CancelCameraCallback(Action callback)
	{
		if (callback != null)
		{
			WorldCameraSwitchEndHandle = (Action)Delegate.Remove(WorldCameraSwitchEndHandle, callback);
			WorldCameraExitHandle = (Action)Delegate.Remove(WorldCameraExitHandle, callback);
			if (WorldCameraSwitchEndHandle == null)
			{
				m_StartCameraSwitch = false;
			}
		}
	}

	private bool TryResolveExitBlendOverride(NewCameraTacticsBase fromTactics, NewCameraTacticsBase toTactics, out CinemachineBlendDefinition blend)
	{
		if (m_HasExitBlendOverride && fromTactics is WorldCommonCameraTacticsManager && (toTactics is NewBigWorldCameraTacticsManager || toTactics is RiderCameraTacticsManager))
		{
			blend = m_ExitBlend;
			return true;
		}
		blend = default;
		return false;
	}

	public void ClearShakeInfo()
	{
		m_CameraTactics.ClearShakeInfo();
	}

	public void SetShakeInfo(WorldCameraShakeInfo info)
	{
		m_CameraTactics.SetShakeInfo(info);
	}

	public void ClearDOFInfo()
	{
		m_CameraTactics.ClearDOFInfo();
	}

	public void SetDOFInfo(WorldCameraDofInfo info)
	{
		m_CameraTactics.SetDOFInfo(info);
	}

	public void PauseCamera()
	{
		if (TryGetSoftLockModeStrategy(out var softLock))
		{
			softLock.SetPaused(isPaused: true);
			m_PausedModeStrategyId = softLock.cameraTacticsId;
		}
		else
		{
			m_PausedModeStrategyId = -1;
			AzurWorld.WorldElapseMgr.CameraTimeFactor(0f, ETimePauseTypeFlag.WorldCamera);
		}
	}

	public void ResumeCamera()
	{
		if (m_PausedModeStrategyId >= 0)
		{
			if (TryGetSoftLockModeStrategy(out var softLock) && softLock.cameraTacticsId == m_PausedModeStrategyId)
			{
				softLock.SetPaused(isPaused: false);
			}
			m_PausedModeStrategyId = -1;
		}
		else
		{
			AzurWorld.WorldElapseMgr.CameraTimeFactor(1f, ETimePauseTypeFlag.WorldCamera);
		}
	}

	private void OnCameraSwitchEnd(EWorlcCameraEvent et, VarList args)
	{
		if ((IsCurrentWorldCamera() || IsCurrentModeStrategy()) && m_StartCameraSwitch)
		{
			DispatchPendingSwitchEnd();
		}
	}

	private bool DispatchPendingSwitchEnd()
	{
		if (!m_StartCameraSwitch)
		{
			return false;
		}
		m_StartCameraSwitch = false;
		Action worldCameraSwitchEndHandle = WorldCameraSwitchEndHandle;
		WorldCameraSwitchEndHandle = null;
		worldCameraSwitchEndHandle?.Invoke();
		return true;
	}

	private void OnCameraExit(EWorlcCameraEvent et, VarList args)
	{
		m_HasExitBlendOverride = false;
		RestoreInputAfterCameraAutoExit();
		WorldCameraExitHandle?.Invoke();
		WorldCameraExitHandle = null;
	}

	private bool IsCurrentWorldCamera()
	{
		NewCameraTacticsBase tactics = CameraManager.GetTactics();
		if (tactics != null)
		{
			return tactics.cameraType == ECameraType.WorldCommon;
		}
		return false;
	}

	private bool IsCurrentModeStrategy()
	{
		NewCameraTacticsBase tactics = CameraManager.GetTactics();
		if (tactics != null)
		{
			return m_ModeStrategies.ContainsKey(tactics.cameraType);
		}
		return false;
	}

	private static ECameraType ModeToECameraType(EWorldCameraMode mode)
	{
		if (mode == EWorldCameraMode.SoftLock)
		{
			return ECameraType.SoftLock;
		}
		return ECameraType.None;
	}

	private NewCameraTacticsBase CreateModeStrategy(EWorldCameraMode mode)
	{
		if (mode == EWorldCameraMode.SoftLock)
		{
			NewCameraTacticsBase tactics = CameraManager.GetTactics(ECameraType.NewWorld);
			if (tactics == null || tactics.cinemachineCameraPrefab == null)
			{
				MJLog.LogError("【关卡相机】 模式策略创建失败：NewWorld 相机不存在");
				return null;
			}
			GameObject gameObject = UnityEngine.Object.Instantiate(tactics.cinemachineCameraPrefab);
			gameObject.name = $"WorldCamera_{mode}";
			CameraFixedFollowBase component = gameObject.GetComponent<CameraFixedFollowBase>();
			if (component != null)
			{
				UnityEngine.Object.DestroyImmediate(component);
			}
			SoftLockCameraTacticsManager softLockCameraTacticsManager = CameraManager.CreateSoftLockTactics(gameObject);
			softLockCameraTacticsManager.SetEnabled(isEnable: false);
			return softLockCameraTacticsManager;
		}
		return null;
	}

	private bool TryRouteToModeStrategy(EWorldCameraMode mode, Transform target, float blendTime, Action cb, CommonArgs ags = null, SoftLockCameraTacticsManager.EFollowTargetType followTargetType = SoftLockCameraTacticsManager.EFollowTargetType.Explicit, WorldCameraConst.EBlendStyle blendStyle = WorldCameraConst.EBlendStyle.EaseInOut)
	{
		ECameraType eCameraType = ModeToECameraType(mode);
		if (eCameraType == ECameraType.None)
		{
			return false;
		}
		if (m_ModeStrategies.TryGetValue(eCameraType, out var value))
		{
			if (value != null && value.cineMachineCamera != null)
			{
				value.SetEnabled(isEnable: false);
				CameraManager.RemoveTacticsWithType(eCameraType);
			}
			m_ModeStrategies.Remove(eCameraType);
		}
		NewCameraTacticsBase newCameraTacticsBase = CreateModeStrategy(mode);
		if (newCameraTacticsBase == null)
		{
			cb?.Invoke();
			return true;
		}
		m_ModeStrategies.set_Item(eCameraType, newCameraTacticsBase);
		WorldCameraSwitchEndHandle = (Action)Delegate.Combine(WorldCameraSwitchEndHandle, cb);
		m_StartCameraSwitch = true;
		m_CameraTactics.SetEnabled(isEnable: false);
		if (blendTime > 0f)
		{
			CameraManager.SetBrainBlendStyle(WorldCameraConst.ToCinemachineBlendType(blendStyle));
			CameraManager.SetBrainBlendTime(blendTime);
		}
		else
		{
			CameraManager.SetBrainBlendStyle(CinemachineBlendDefinition.Style.Cut);
		}
		if (mode == EWorldCameraMode.SoftLock)
		{
			Transform value2 = null;
			ags?.TryGetValue<Transform>("LookAt", out value2);
			if (value2 == null)
			{
				value2 = target;
			}
			float maxDeflectionAngle = ags?.GetValueOrDefault("MaxDeflectionAngle", 30f) ?? 30f;
			Vector3 targetOffset = Vector3.zero;
			if (ags != null && ags.TryGetValue<List<Vector3>>("TargetOffset", out var value3) && value3 != null && value3.Count > 0)
			{
				targetOffset = value3.get_Item(0);
			}
			float fov = 0f;
			if (ags != null && ags.TryGetValue<List<float>>("Fov", out var value4) && value4 != null && value4.Count > 0)
			{
				fov = value4.get_Item(0);
			}
			SoftLockCameraTacticsManager obj = newCameraTacticsBase as SoftLockCameraTacticsManager;
			obj?.Enter(target, followTargetType, m_CameraTactics.RealFollow, m_CameraTactics.RealLookAt, value2, maxDeflectionAngle, targetOffset, fov);
			float duration = ags?.GetValueOrDefault("AutoExitDuration", 0f) ?? 0f;
			float exitBlendTime = ags?.GetValueOrDefault("AutoExitBlendTime", -1f) ?? (-1f);
			obj?.StartAutoExitTimer(duration, exitBlendTime, anchorToSwitchEnd: true);
		}
		return true;
	}

	private bool TryExitModeStrategy(float blendTime, Action cb, WorldCameraConst.EBlendStyle blendStyle = WorldCameraConst.EBlendStyle.EaseInOut)
	{
		NewCameraTacticsBase tactics = CameraManager.GetTactics();
		NewCameraTacticsBase newCameraTacticsBase = null;
		if (tactics != null && m_ModeStrategies.TryGetValue(tactics.cameraType, out var value) && value == tactics)
		{
			newCameraTacticsBase = value;
		}
		else
		{
			foreach (KeyValuePair<ECameraType, NewCameraTacticsBase> modeStrategy in m_ModeStrategies)
			{
				if (modeStrategy.Value != null && modeStrategy.Value.cineMachineCamera != null && CameraManager.GetTactics(modeStrategy.Key) == modeStrategy.Value)
				{
					newCameraTacticsBase = modeStrategy.Value;
					break;
				}
			}
		}
		if (newCameraTacticsBase == null)
		{
			return false;
		}
		ECameraType cameraType = newCameraTacticsBase.cameraType;
		bool flag = tactics == newCameraTacticsBase;
		WorldCameraExitHandle = (Action)Delegate.Combine(WorldCameraExitHandle, cb);
		m_ModeStrategies.Remove(cameraType);
		if (blendTime > 0f)
		{
			CameraManager.SetBrainBlendStyle(WorldCameraConst.ToCinemachineBlendType(blendStyle));
			CameraManager.SetBrainBlendTime(blendTime);
		}
		else
		{
			CameraManager.SetBrainBlendStyle(CinemachineBlendDefinition.Style.Cut);
		}
		if (cameraType == ECameraType.SoftLock)
		{
			(newCameraTacticsBase as SoftLockCameraTacticsManager)?.Exit(blendTime);
			return true;
		}
		newCameraTacticsBase.SetEnabled(isEnable: false);
		if (!flag)
		{
			CameraManager.RemoveTactics(newCameraTacticsBase);
			Dispatch(EWorlcCameraEvent.CameraExit);
		}
		return true;
	}

	private bool TryGetSoftLockModeStrategy(out SoftLockCameraTacticsManager softLock)
	{
		softLock = null;
		if (!m_ModeStrategies.TryGetValue(ECameraType.SoftLock, out var value) || !(value is SoftLockCameraTacticsManager softLockCameraTacticsManager) || softLockCameraTacticsManager.cineMachineCamera == null || CameraManager.GetTactics(ECameraType.SoftLock) != softLockCameraTacticsManager)
		{
			return false;
		}
		softLock = softLockCameraTacticsManager;
		return true;
	}

	private void CopyCurrentCamera()
	{
	}

	public bool PlayConfigCameraAnim(int configId, float cutInTime = 0f, float cutOutTime = 0f, Action cb = null)
	{
		TDWorldCameraAnim data = TDBaseTable<TDWorldCameraAnimTable, TDWorldCameraAnim, int>.GetData(configId);
		if (data != null)
		{
			switch ((WorldCameraConst.ECameraAnimType)data.animType)
			{
			case WorldCameraConst.ECameraAnimType.ArtCameraAnim:
			{
				string prefabAdress2 = "Config/World/CameraAnim/ArtAnim/" + data.resource + ".prefab";
				return PlayArtCameraAnim(prefabAdress2, cutInTime, cutOutTime, cb);
			}
			case WorldCameraConst.ECameraAnimType.OrbitCamera:
			{
				string prefabAdress = "Config/World/CameraAnim/ArtAnim/" + data.resource;
				return PlayArtCameraAnim(prefabAdress, cutInTime, cutOutTime, cb);
			}
			}
		}
		return false;
	}

	public bool PlayTraceCameraAnim(object trace, float duration, float cutInTime = 0f, float cutOutTime = 0f, bool stayEnd = false, Action cb = null)
	{
		CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
		commonArgs.SetValue("StayEnd", stayEnd);
		commonArgs.SetValue("EnterDuration", cutInTime);
		commonArgs.SetValue("ExitDuration", cutOutTime);
		if (cutInTime > 0f)
		{
			commonArgs.SetValue("EnterBlendStyle", WorldCameraConst.EBlendStyle.EaseInOut);
		}
		else
		{
			commonArgs.SetValue("EnterBlendStyle", WorldCameraConst.EBlendStyle.CutIn);
		}
		if (cutOutTime > 0f)
		{
			commonArgs.SetValue("ExitBlendStyle", WorldCameraConst.EBlendStyle.EaseInOut);
		}
		else
		{
			commonArgs.SetValue("ExitBlendStyle", WorldCameraConst.EBlendStyle.CutIn);
		}
		CameraAnimExitHandle = cb;
		bool result = m_CameraAnimTactics.PlayTraceCameraAnim(trace, duration, commonArgs);
		commonArgs.Free();
		m_CameraAnimTactics.SetEnabled(isEnable: true);
		return result;
	}

	public void PlayTraceCameraAnim(object trace, float duration, CommonArgs args)
	{
		m_CameraAnimTactics.PlayTraceCameraAnim(trace, duration, args);
	}

	public void PlayCameraAnim(Transform center, int configId)
	{
	}

	public void PlayCameraAnim(Transform center, int configId, CommonArgs args)
	{
	}

	public bool PlayArtCameraAnim(string prefabAdress, float cutInTime = 0f, float cutOutTime = 0f, Action cb = null)
	{
		bool result = false;
		if (m_ArtCameraAnimGo != null || m_ArtCameraAnimHandler != null)
		{
			return result;
		}
		m_ArtCameraAnimGo = PrefabManager.Instance.Instantiate(prefabAdress, EAssetOperationModule.World);
		if (m_ArtCameraAnimGo != null)
		{
			WorldCameraAnimHelper component = m_ArtCameraAnimGo.GetComponent<WorldCameraAnimHelper>();
			if (component == null || component.VirtualCamera == null)
			{
				return result;
			}
			component.VirtualCamera.enabled = false;
			CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
			m_ArtCameraAnimHandler = CreateTimelineWrapper(component.Director, commonArgs);
			m_ArtCameraAnimHandler.Play();
			component.Director.Evaluate();
			component.VirtualCamera.enabled = true;
			result = PlayTraceCameraAnim(component.VirtualCamera, m_ArtCameraAnimHandler.Duration, cutInTime, cutOutTime, stayEnd: false, cb);
			commonArgs.Free();
		}
		return result;
	}

	public void StopCameraAnim(float blendTime = 0f, WorldCameraConst.EBlendStyle blendStyle = WorldCameraConst.EBlendStyle.CutIn)
	{
		if (IsPlayingCameraAnim())
		{
			if (blendTime > 0f)
			{
				CameraManager.SetBrainBlendStyle(WorldCameraConst.ToCinemachineBlendType(blendStyle));
				CameraManager.SetBrainBlendTime(blendTime);
			}
			else
			{
				CameraManager.SetBrainBlendStyle(CinemachineBlendDefinition.Style.Cut);
			}
		}
		if (m_CameraAnimTactics.IsPlaying())
		{
			OnCameraAnimEnd();
		}
		m_CameraAnimTactics.SetEnabled(isEnable: false);
		if (m_ArtCameraAnimHandler != null)
		{
			m_ArtCameraAnimHandler.Destroy();
			m_ArtCameraAnimHandler = null;
			if (m_ArtCameraAnimGo != null)
			{
				PrefabManager.Instance.Destroy(m_ArtCameraAnimGo);
				m_ArtCameraAnimGo = null;
			}
		}
	}

	public bool IsPlayingCameraAnim()
	{
		if (CameraManager.GetTactics() == null)
		{
			return false;
		}
		return CameraManager.GetTactics().cameraType == ECameraType.WorldCameraAnim;
	}

	private void OnCameraAnimEnd()
	{
		CameraAnimExitHandle?.Invoke();
		CameraAnimExitHandle = null;
	}

	private AzurTimelineHandler CreateTimelineWrapper(PlayableDirector director, CommonArgs args, string timelinePath = "")
	{
		bool flag = false;
		TimelineAsset timelineAsset = director.playableAsset as TimelineAsset;
		AssetOperation assetOperation = default;
		if (!string.IsNullOrEmpty(timelinePath))
		{
			assetOperation = AssetManager.Instance.LoadAssetSync<TimelineAsset>(timelinePath, EAssetOperationModule.None);
			timelineAsset = assetOperation.GetAsset<TimelineAsset>();
			flag = true;
		}
		if (timelineAsset == null)
		{
			return null;
		}
		director.playableAsset = timelineAsset;
		List<UnityEngine.Object> list = new List<UnityEngine.Object>();
		TimelineUtility.CloneAndReBindTimelineAsset(director, null, list);
		if (flag)
		{
			assetOperation.Dispose();
		}
		m_TimelineIdGenerator++;
		AzurTimelineWrapper azurTimelineWrapper = new AzurTimelineWrapper();
		AzurTimelineConst.UpdateModel valueOrDefault = args.GetValueOrDefault("UpdateModel", AzurTimelineConst.UpdateModel.WorldUpdate);
		azurTimelineWrapper.Init(m_TimelineIdGenerator, director, valueOrDefault);
		m_CameraAnimTimelines.set_Item(m_TimelineIdGenerator, azurTimelineWrapper);
		AzurTimelineHandler azurTimelineHandler = PoolManager.Instance.FastGet<AzurTimelineHandler>();
		azurTimelineHandler.Init(azurTimelineWrapper);
		azurTimelineHandler.cachedNewObjs = list;
		return azurTimelineHandler;
	}

	internal void DestroyTimelineWrapper(int id)
	{
		if (m_CameraAnimTimelines.Remove(id, out var value))
		{
			value.Dispose();
		}
	}

	private void TickCameraAnimTimelines(float deltaTime)
	{
		foreach (AzurTimelineWrapper value in m_CameraAnimTimelines.Values)
		{
			value.Tick(deltaTime);
			if (value.GetTime() >= value.GetDuration())
			{
				m_DoneCameraAnimTimelines.Add(value);
			}
		}
		foreach (AzurTimelineWrapper doneCameraAnimTimeline in m_DoneCameraAnimTimelines)
		{
			DestroyTimelineWrapper(doneCameraAnimTimeline.Id);
		}
		m_DoneCameraAnimTimelines.Clear();
	}

	private void DisposeCameraAnimTimelines()
	{
		m_TimelineIdGenerator = 0;
		int[] array = m_CameraAnimTimelines.Keys.ToArray();
		foreach (int id in array)
		{
			DestroyTimelineWrapper(id);
		}
		m_DoneCameraAnimTimelines.Clear();
	}

	private void LockTaskCameraGazeInput()
	{
		if (!m_TaskCameraGazeInputLocked)
		{
			m_TaskCameraGazeInputLocked = true;
			CameraManager.SetControlCameraWithMouse(value: false, CameraForbidInputReason.TaskCameraGaze);
		}
	}

	private void UnlockTaskCameraGazeInput()
	{
		if (m_TaskCameraGazeInputLocked)
		{
			m_TaskCameraGazeInputLocked = false;
			CameraManager.SetControlCameraWithMouse(value: true, CameraForbidInputReason.TaskCameraGaze);
		}
	}

	private void RegisterTaskCameraGazeReconnectListener()
	{
		NetManager.RegisterGameConnectEvent(EGameConnectStatus.StartFullReconnect, OnTaskCameraGazeStartFullReconnect);
	}

	private void UnregisterTaskCameraGazeReconnectListener()
	{
		NetManager.UnregisterGameConnectEvent(EGameConnectStatus.StartFullReconnect, OnTaskCameraGazeStartFullReconnect);
	}

	private void AddTaskCameraGazeMainControlListener()
	{
		if (!m_TaskCameraGazeMainControlListening)
		{
			AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnTaskCameraGazeMainControlSet);
			m_TaskCameraGazeMainControlListening = true;
		}
	}

	private void RemoveTaskCameraGazeMainControlListener()
	{
		if (m_TaskCameraGazeMainControlListening)
		{
			AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnTaskCameraGazeMainControlSet);
			m_TaskCameraGazeMainControlListening = false;
		}
	}

	private void OnTaskCameraGazeMainControlSet(EPlayerEvent id, VarList args)
	{
		if (m_TaskCameraGazeTactics != null && m_TaskCameraGazeTactics.GetActiveGazeData() != null && !m_TaskCameraGazeEnd.IsEnding)
		{
			m_TaskCameraGazeTactics.RefreshMainTransformFromControllingEntity();
		}
	}

	private void OnTaskCameraGazeStartFullReconnect(EGameConnectStatus id, VarList args)
	{
		if (m_TaskCameraGazeTactics != null && m_TaskCameraGazeTactics.GetActiveGazeData() != null)
		{
			EndTaskCameraGazeForced(0f, CinemachineBlendDefinition.Style.Cut, m_TaskCameraGazeEnd.GazeFlowComplete);
		}
	}

	private TaskWorldCameraGazeTacticsManager GetOrCreateTaskCameraGazeTactics()
	{
		if (m_TaskCameraGazeTactics != null)
		{
			return m_TaskCameraGazeTactics;
		}
		m_TaskCameraGazeTactics = CameraManager.GetTactics(ECameraType.TaskWorldCameraGaze) as TaskWorldCameraGazeTacticsManager;
		if (m_TaskCameraGazeTactics == null)
		{
			m_TaskCameraGazeTactics = CameraManager.CreateTaskWorldCameraGazeTactics();
		}
		return m_TaskCameraGazeTactics;
	}

	private void EnsureTaskCameraGazeReadyForBegin()
	{
		if (m_TaskCameraGazeTactics == null && CameraManager.GetTactics(ECameraType.TaskWorldCameraGaze) != null)
		{
			CameraManager.RemoveTacticsWithType(ECameraType.TaskWorldCameraGaze);
		}
	}

	private void TickTaskCameraGazeState()
	{
		if (!m_TaskCameraGazeEnd.TickHold(TimeManager.pause, out var holdExpired) && holdExpired)
		{
			StartEndTaskCameraGaze(0f, CinemachineBlendDefinition.Style.Cut, null, returnToOrigin: true, forceImmediate: true, m_TaskCameraGazeEnd.PendingGazeData);
		}
	}

	private void AddTaskCameraGazeSwitchStateListener()
	{
		if (!m_TaskCameraGazeEnd.SwitchStateListening)
		{
			CameraManager.cameraSwicthStateHandler.Add(OnTaskCameraGazeSwitchStateChanged);
			m_TaskCameraGazeEnd.SwitchStateListening = true;
		}
	}

	private void RemoveTaskCameraGazeSwitchStateListener()
	{
		if (m_TaskCameraGazeEnd.SwitchStateListening)
		{
			CameraManager.cameraSwicthStateHandler.Remove(OnTaskCameraGazeSwitchStateChanged);
			m_TaskCameraGazeEnd.SwitchStateListening = false;
		}
	}

	private void OnTaskCameraGazeSwitchStateChanged(NewCameraTacticsBase tactics, ECameraSwitchState state)
	{
		if (tactics == m_TaskCameraGazeTactics)
		{
			if (m_TaskCameraGazeEnd.IsEnding)
			{
				if (state == ECameraSwitchState.SwitchExitFinish)
				{
					CompleteTaskCameraGazeEndFlow();
				}
			}
			else if (state == ECameraSwitchState.SwitchEnterFinish)
			{
				m_TaskCameraGazeEnd.ApplySavedBrainDefaultBlend();
			}
			else if (!m_IgnoringGazeSwitchExit && state == ECameraSwitchState.SwitchExit && CameraManager.isPassiveSwitchExit)
			{
				ECameraType tacticsType = CameraManager.GetTacticsType();
				if (ShouldInterruptGazeForPreemptCamera(tacticsType))
				{
					InterruptTaskCameraGazeByPreemptCamera(tacticsType);
				}
				else if (ShouldSuspendGazeForPreemptCamera(tacticsType))
				{
					SuspendTaskCameraGaze();
				}
			}
		}
		else if (state == ECameraSwitchState.SwitchExitFinish && CanSuspendOrResumeTaskCameraGaze() && m_TaskCameraGazeTactics.IsGazeClockPaused)
		{
			ECameraType tacticsType2 = CameraManager.GetTacticsType();
			if (!ShouldSuspendGazeForPreemptCamera(tacticsType2) && !ShouldInterruptGazeForPreemptCamera(tacticsType2))
			{
				ResumeTaskCameraGaze();
			}
		}
	}

	private static bool ShouldInterruptGazeForPreemptCamera(ECameraType toType)
	{
		switch (toType)
		{
		case ECameraType.UltimateSkill:
		case ECameraType.SkillTimeline:
		case ECameraType.StartBattle:
		case ECameraType.PetCommon:
		case ECameraType.PetBreak:
		case ECameraType.BattleCommon:
		case ECameraType.LookAt:
		case ECameraType.BossBigCourage:
		case ECameraType.Break:
		case ECameraType.LookAtBossBigCourage:
		case ECameraType.Photo:
		case ECameraType.LastKill:
			return true;
		default:
			return false;
		}
	}

	private static bool ShouldSuspendGazeForPreemptCamera(ECameraType toType)
	{
		if (toType == ECameraType.Menu || (uint)(toType - 40) <= 1u || (uint)(toType - 43) <= 2u)
		{
			return true;
		}
		return false;
	}

	public static bool TryGetTaskCameraGazePreemptBlend(NewCameraTacticsBase fromTactics, NewCameraTacticsBase toTactics, out CinemachineBlendDefinition blend)
	{
		blend = default;
		if (fromTactics == null || toTactics == null)
		{
			return false;
		}
		if (fromTactics.cameraType != ECameraType.TaskWorldCameraGaze || !ShouldSuspendGazeForPreemptCamera(toTactics.cameraType))
		{
			return false;
		}
		if (fromTactics.cineMachineCamera != null)
		{
			fromTactics.cineMachineCamera.m_Transitions.m_InheritPosition = false;
		}
		if (toTactics.cineMachineCamera != null)
		{
			toTactics.cineMachineCamera.m_Transitions.m_InheritPosition = false;
		}
		blend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Style.Cut, 0f);
		return true;
	}

	private void InterruptTaskCameraGazeByPreemptCamera(ECameraType toType)
	{
		if (m_TaskCameraGazeTactics != null && m_TaskCameraGazeTactics.GetActiveGazeData() != null)
		{
			EndTaskCameraGazeForced(0f, CinemachineBlendDefinition.Style.Cut, m_TaskCameraGazeEnd.GazeFlowComplete);
		}
	}

	private bool CanSuspendOrResumeTaskCameraGaze()
	{
		if (m_TaskCameraGazeTactics != null && m_TaskCameraGazeTactics.GetActiveGazeData() != null)
		{
			return !m_TaskCameraGazeEnd.IsEnding;
		}
		return false;
	}

	public void SuspendTaskCameraGaze()
	{
		if (CanSuspendOrResumeTaskCameraGaze() && !m_TaskCameraGazeTactics.IsGazeClockPaused)
		{
			m_TaskCameraGazeTactics.SetGazeClockPaused(paused: true);
			m_TaskCameraGazeEnd.ApplySavedBrainDefaultBlend();
			if (m_TaskCameraGazeTactics.IsGazeVirtualCameraEnabled())
			{
				m_IgnoringGazeSwitchExit = true;
				m_TaskCameraGazeTactics.SetEnabled(isEnable: false);
				m_IgnoringGazeSwitchExit = false;
			}
		}
	}

	public void ResumeTaskCameraGaze()
	{
		if (!CanSuspendOrResumeTaskCameraGaze())
		{
			return;
		}
		bool isGazeClockPaused = m_TaskCameraGazeTactics.IsGazeClockPaused;
		bool flag = !m_TaskCameraGazeTactics.IsGazeVirtualCameraEnabled();
		if (isGazeClockPaused || flag)
		{
			if (isGazeClockPaused)
			{
				m_TaskCameraGazeTactics.SetGazeClockPaused(paused: false);
			}
			if (flag)
			{
				m_TaskCameraGazeTactics.RefreshMainTransformFromControllingEntity();
				m_TaskCameraGazeTactics.ApplyResumeCutBlend();
				m_TaskCameraGazeTactics.ForceEnterBlendOnce();
				m_TaskCameraGazeTactics.SetEnabled(isEnable: true);
			}
		}
	}

	private void PrepareGazeExitView(bool returnToOrigin, TaskCameraGazeData gazeData)
	{
		if ((m_TaskCameraGazeTactics == null || !m_TaskCameraGazeTactics.PreserveCurrentViewToNewWorldCamera()) && returnToOrigin)
		{
			if (gazeData == null)
			{
				gazeData = m_TaskCameraGazeEnd.PendingGazeData;
			}
			if (gazeData == null)
			{
				gazeData = m_TaskCameraGazeTactics.GetActiveGazeData();
			}
			if (gazeData == null)
			{
				m_TaskCameraGazeEnd.RestoreChainAnchor();
				return;
			}
			if (!TaskCameraGazeSnapshotHelper.TryGetControllingMainTransform(out var mainTransform))
			{
				m_TaskCameraGazeEnd.RestoreChainAnchor();
				return;
			}
			float newWorldCameraDistance = (m_TaskCameraGazeEnd.ChainAnchorValid ? m_TaskCameraGazeEnd.ChainAnchor.cameraDistance : 0f);
			TaskCameraGazeSnapshotHelper.ApplyReturnToPlayerBackView(mainTransform, gazeData.exitBoomYawDegrees, gazeData.exitBoomArmHeight, newWorldCameraDistance);
		}
	}

	private void DeactivateGazeTacticsForExit()
	{
		if (m_TaskCameraGazeTactics != null)
		{
			m_TaskCameraGazeTactics.EndGazeAndDeactivate();
			TaskCameraGazeSnapshotHelper.EnsureNewWorldCameraLive();
		}
	}

	private void EnsureGazeTacticsSwitchExitFinished()
	{
		m_TaskCameraGazeTactics?.OnSwitchExitFinish();
	}

	private void FinishTaskCameraGaze(TaskCameraGazeData data, Action onComplete)
	{
		bool returnToOrigin = data?.returnToOrigin ?? true;
		float exitBlendTime = data?.exitDuration ?? (-1f);
		CinemachineBlendDefinition.Style exitBlendStyle = (CinemachineBlendDefinition.Style)(data?.exitBlendStyle ?? 1);
		StartEndTaskCameraGaze(exitBlendTime, exitBlendStyle, onComplete, returnToOrigin, forceImmediate: false, data);
	}

	public void BeginTaskCameraGaze(TaskCameraGazeData data, int taskId, TaskCore taskCore, Action onComplete)
	{
		if (data == null)
		{
			onComplete?.Invoke();
			return;
		}
		if (!TaskCameraGazeLookAtResolver.TryResolveLookAtWorldPosition(data, taskId, taskCore, out var worldPosition))
		{
			onComplete?.Invoke();
			return;
		}
		if (!TaskCameraGazeSnapshotHelper.TryGetControllingMainTransform(out var mainTransform))
		{
			onComplete?.Invoke();
			return;
		}
		m_TaskCameraGazeEnd.PrepareForBegin();
		EnsureTaskCameraGazeReadyForBegin();
		TaskWorldCameraGazeTacticsManager orCreateTaskCameraGazeTactics = GetOrCreateTaskCameraGazeTactics();
		if (orCreateTaskCameraGazeTactics == null)
		{
			onComplete?.Invoke();
			return;
		}
		m_TaskCameraGazeEnd.EnsureChainAnchor();
		m_TaskCameraGazeEnd.PendingGazeData = data;
		m_TaskCameraGazeEnd.GazeFlowComplete = onComplete;
		m_TaskCameraGazeEnd.SaveBrainDefaultBlendBeforeGaze();
		CameraManager.SetBrainBlendStyle(data.enterBlendStyle);
		CameraManager.SetBrainBlendTime(Mathf.Max(0f, data.enterDuration));
		orCreateTaskCameraGazeTactics.ForceEnterBlendOnce();
		AddTaskCameraGazeSwitchStateListener();
		AddTaskCameraGazeMainControlListener();
		orCreateTaskCameraGazeTactics.BeginGazeSession(data, worldPosition, mainTransform, taskId, taskCore, () =>
		{
			FinishTaskCameraGaze(data, onComplete);
		});
		LockTaskCameraGazeInput();
		orCreateTaskCameraGazeTactics.SetEnabled(isEnable: true);
		m_TaskCameraGazeEnd.ApplySavedBrainDefaultBlend();
	}

	public void EndTaskCameraGazeForced(float exitBlendTime = -1f, CinemachineBlendDefinition.Style exitBlendStyle = CinemachineBlendDefinition.Style.EaseInOut, Action cb = null, bool returnToOrigin = true)
	{
		StartEndTaskCameraGaze(exitBlendTime, exitBlendStyle, cb, returnToOrigin, forceImmediate: true, null);
	}

	private void StartEndTaskCameraGaze(float exitBlendTime, CinemachineBlendDefinition.Style exitBlendStyle, Action cb, bool returnToOrigin, bool forceImmediate, TaskCameraGazeData gazeData)
	{
		if (m_TaskCameraGazeTactics == null)
		{
			m_TaskCameraGazeEnd.CancelHold();
			m_TaskCameraGazeEnd.ClearChainAnchor();
			RemoveTaskCameraGazeMainControlListener();
			UnlockTaskCameraGazeInput();
			m_TaskCameraGazeEnd.RestoreBrainDefaultBlendAfterGaze();
			cb?.Invoke();
			return;
		}
		m_TaskCameraGazeEnd.CancelHold();
		if (!returnToOrigin && !forceImmediate)
		{
			m_TaskCameraGazeEnd.BeginHold(cb);
			return;
		}
		m_TaskCameraGazeEnd.AppendPendingComplete(cb);
		if (!m_TaskCameraGazeEnd.IsEnding)
		{
			m_TaskCameraGazeEnd.IsEnding = true;
			AddTaskCameraGazeSwitchStateListener();
			bool gazeWasLive = m_TaskCameraGazeTactics.cineMachineCamera != null && m_TaskCameraGazeTactics.cineMachineCamera.enabled;
			PrepareGazeExitView(returnToOrigin, gazeData);
			m_TaskCameraGazeTactics.ApplyExitBlendDefinition(exitBlendTime, exitBlendStyle);
			TaskCameraGazeEndContext.ApplyExitBlend(exitBlendTime, exitBlendStyle);
			DeactivateGazeTacticsForExit();
			if (!TaskCameraGazeEndContext.ShouldWaitForExitBlend(exitBlendTime, m_TaskCameraGazeTactics, gazeWasLive))
			{
				EnsureGazeTacticsSwitchExitFinished();
				CompleteTaskCameraGazeEndFlow();
			}
		}
	}

	private void CompleteTaskCameraGazeEndFlow()
	{
		Action action = m_TaskCameraGazeEnd.TakePendingComplete();
		m_TaskCameraGazeEnd.IsEnding = false;
		m_TaskCameraGazeEnd.PendingGazeData = null;
		m_TaskCameraGazeEnd.GazeFlowComplete = null;
		m_TaskCameraGazeEnd.ClearChainAnchor();
		RemoveTaskCameraGazeSwitchStateListener();
		RemoveTaskCameraGazeMainControlListener();
		EnsureGazeTacticsSwitchExitFinished();
		UnlockTaskCameraGazeInput();
		m_TaskCameraGazeEnd.RestoreBrainDefaultBlendAfterGaze();
		action?.Invoke();
	}

	private void DisposeTaskCameraGaze(bool destroyTactics = false)
	{
		m_IgnoringGazeSwitchExit = false;
		m_TaskCameraGazeEnd.CancelHold();
		RemoveTaskCameraGazeSwitchStateListener();
		RemoveTaskCameraGazeMainControlListener();
		m_TaskCameraGazeEnd.IsEnding = false;
		m_TaskCameraGazeEnd.PendingComplete = null;
		m_TaskCameraGazeEnd.PendingGazeData = null;
		m_TaskCameraGazeEnd.GazeFlowComplete = null;
		m_TaskCameraGazeEnd.ClearChainAnchor();
		if (m_TaskCameraGazeTactics != null)
		{
			m_TaskCameraGazeTactics.EndGazeAndDeactivate();
			EnsureGazeTacticsSwitchExitFinished();
		}
		UnlockTaskCameraGazeInput();
		m_TaskCameraGazeEnd.RestoreBrainDefaultBlendAfterGaze();
		if (destroyTactics)
		{
			CameraManager.RemoveTacticsWithType(ECameraType.TaskWorldCameraGaze);
			m_TaskCameraGazeTactics = null;
		}
	}

	private void RegisterSoftLockRangeEvent()
	{
		SoftLockRangeEvent.OnSoftLockRangeAction += OnSoftLockRangeAction;
	}

	private void UnregisterSoftLockRangeEvent()
	{
		SoftLockRangeEvent.OnSoftLockRangeAction -= OnSoftLockRangeAction;
	}

	private void UpdateSoftLockSnapshot(int cfgId, Transform followTarget, Transform lookAtTarget, SoftLockCameraTacticsManager.EFollowTargetType followTargetType, float autoExitDuration, float exitBlendTime, bool isForbidInput)
	{
		m_SoftLockSnapshot = new SoftLockDispatchSnapshot
		{
			cfgId = cfgId,
			lookAtTarget = lookAtTarget,
			followTarget = followTarget,
			followTargetType = followTargetType,
			autoExitDuration = autoExitDuration,
			exitBlendTime = exitBlendTime,
			isForbidInput = isForbidInput
		};
		m_HasSoftLockSnapshot = true;
	}

	private void ClearSoftLockSnapshot()
	{
		m_SoftLockSnapshot = default;
		m_HasSoftLockSnapshot = false;
	}

	public void StartCameraAutoExitTimer(float duration, float exitBlendTime, bool checkSoftLockSession)
	{
		StopCameraAutoExitTimer();
		if (duration <= 0f)
		{
			return;
		}
		Timer timer = AzurWorld.Instance?.worldTimer;
		if (timer == null)
		{
			return;
		}
		m_CameraAutoExitTimerId = timer.Once((float _) =>
		{
			m_CameraAutoExitTimerId = 0;
			if ((!checkSoftLockSession || IsSoftLockSessionAlive()) && (!DispatchPendingSwitchEnd() || !m_StartCameraSwitch))
			{
				ExitCamera(exitBlendTime, RestoreInputAfterCameraAutoExit);
			}
		}, duration, "CameraAutoExit");
	}

	public void StopCameraAutoExitTimer()
	{
		if (m_CameraAutoExitTimerId != 0)
		{
			AzurWorld.Instance?.worldTimer?.Stop(m_CameraAutoExitTimerId);
			m_CameraAutoExitTimerId = 0;
		}
	}

	public void RestoreInputAfterCameraAutoExit()
	{
		InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.TaskPlayCamera);
		(CameraManager.GetTactics(ECameraType.SoftLock) as SoftLockCameraTacticsManager)?.SetInputForbidden(forbidden: false);
	}

	private bool IsSoftLockSessionAlive()
	{
		SoftLockCameraTacticsManager softLockCameraTacticsManager = CameraManager.GetTactics(ECameraType.SoftLock) as SoftLockCameraTacticsManager;
		if (softLockCameraTacticsManager?.cineMachineCamera != null)
		{
			return softLockCameraTacticsManager.cineMachineCamera.enabled;
		}
		return false;
	}

	private void RestoreSoftLockRangeInputIfArmed()
	{
		if (m_SoftLockRangeInputForbidden)
		{
			m_SoftLockRangeInputForbidden = false;
			InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.TaskPlayCamera);
			(CameraManager.GetTactics(ECameraType.SoftLock) as SoftLockCameraTacticsManager)?.SetInputForbidden(forbidden: false);
		}
	}

	public void ArmSoftLockFromTask(int cfgId, Transform followTarget, Transform lookAtTarget, SoftLockCameraTacticsManager.EFollowTargetType followTargetType, float autoExitDuration, float exitBlendTime, bool isForbidInput)
	{
		UpdateSoftLockSnapshot(cfgId, followTarget, lookAtTarget, followTargetType, autoExitDuration, exitBlendTime, isForbidInput);
	}

	private void OnSoftLockRangeAction(ESoftLockRangeAction action, int taskId, int nodeId, int index)
	{
		SoftLockCameraTacticsManager softLock;
		switch (action)
		{
		case ESoftLockRangeAction.Exit:
			RestoreSoftLockRangeInputIfArmed();
			if (TryGetSoftLockModeStrategy(out softLock))
			{
				ExitCamera(m_HasSoftLockSnapshot ? m_SoftLockSnapshot.exitBlendTime : (-1f), null, WorldCameraConst.EBlendStyle.Linear);
			}
			break;
		case ESoftLockRangeAction.Enter:
		{
			if (TryGetSoftLockModeStrategy(out softLock) || !m_HasSoftLockSnapshot)
			{
				break;
			}
			SoftLockDispatchSnapshot softLockSnapshot = m_SoftLockSnapshot;
			Transform transform = softLockSnapshot.followTarget;
			if (softLockSnapshot.followTargetType == SoftLockCameraTacticsManager.EFollowTargetType.MainControl)
			{
				transform = EntityManager.ControllingEntity?.entity?.transform?.GetRawTransform();
			}
			if (!(transform == null) && !(softLockSnapshot.lookAtTarget == null))
			{
				ChangeToCamera(softLockSnapshot.cfgId, transform, softLockSnapshot.lookAtTarget, softLockSnapshot.followTargetType, null, softLockSnapshot.autoExitDuration, softLockSnapshot.exitBlendTime, WorldCameraConst.EBlendStyle.Linear, softLockSnapshot.isForbidInput);
				if (softLockSnapshot.isForbidInput)
				{
					m_SoftLockRangeInputForbidden = true;
					InputManager.ForbidInput(fobid: true, InputManager.EForbidInputReason.TaskPlayCamera);
					(CameraManager.GetTactics(ECameraType.SoftLock) as SoftLockCameraTacticsManager)?.SetInputForbidden(forbidden: true);
				}
				if (m_PausedModeStrategyId >= 0)
				{
					PauseCamera();
				}
			}
			break;
		}
		}
	}
}
