using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Cinemachine;
using Gameplay.Tools.RailEditor;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld.WorldCommonCamera;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class RailTrackComponent : CameraComponent
{
	private RuntimeRail m_RuntimeRail;

	private bool m_Enabled;

	private bool m_RailCreatedByMe;

	private AssetOperation m_RailConfigLoadOperation;

	private RailConfig m_RailConfig;

	private int m_CurrentGroupId = -1;

	private bool m_Paused;

	private bool m_TransitionRunning;

	private float m_TransitionTime;

	private float m_TransitionRemain;

	private MyCurve m_TransitionCurve;

	private Vector3 m_OPosition;

	private Vector3 m_TPosition;

	private Quaternion m_ORotation;

	private Quaternion m_TRotation;

	private Vector3 m_TransitionStartPosition;

	private Quaternion m_TransitionStartRotation;

	private WorldCameraContext m_Ctx;

	private float m_SpeedRatio = 1f;

	private Vector3 m_Offset = Vector3.zero;

	private Quaternion m_ViewDirectionOffset = Quaternion.identity;

	public RuntimeRail runtimeRail => m_RuntimeRail;

	public Vector3 currentPosition
	{
		get
		{
			if (m_RuntimeRail == null)
			{
				return Vector3.zero;
			}
			return m_RuntimeRail.GetCurrentPosition(m_Offset);
		}
	}

	public Quaternion currentRotation
	{
		get
		{
			if (m_RuntimeRail == null)
			{
				return Quaternion.identity;
			}
			return m_RuntimeRail.GetCurrentRMFRotation() * m_ViewDirectionOffset;
		}
	}

	public Quaternion currentRMFRotation
	{
		get
		{
			if (m_RuntimeRail == null)
			{
				return Quaternion.identity;
			}
			return m_RuntimeRail.GetCurrentRMFRotation();
		}
	}

	public Vector3 transitionPosition
	{
		get
		{
			if (!m_TransitionRunning)
			{
				return currentPosition;
			}
			return m_OPosition;
		}
	}

	public Quaternion transitionRotation
	{
		get
		{
			if (!m_TransitionRunning)
			{
				return currentRotation;
			}
			return m_ORotation;
		}
	}

	public override void Init(NewCameraTacticsBase owner, object option)
	{
		base.Init(owner, option);
		m_Ctx = option as WorldCameraContext;
		ReleaseRuntimeRail();
		ReleaseRailConfig();
		m_Enabled = false;
		m_Paused = false;
		m_TransitionRunning = false;
		m_SpeedRatio = 1f;
		m_Offset = Vector3.zero;
		m_ViewDirectionOffset = Quaternion.identity;
	}

	public void Bind(Rail railConfig, Vector3 groupPosition, Quaternion groupRotation)
	{
		m_CurrentGroupId = -1;
		EnsureRuntimeRail();
		if (m_RuntimeRail != null)
		{
			m_RuntimeRail.SetConfig(railConfig, groupPosition, groupRotation);
		}
	}

	public bool BindByGroupId(int groupId, int railIndex = 0)
	{
		if (!LoadRailConfig(groupId))
		{
			return false;
		}
		RailGroup railGroups = m_RailConfig.railGroups;
		if (railGroups == null)
		{
			MJLog.LogError("RailTrackComponent.BindByGroupId railGroups is null, groupId={0}", groupId, ELogModule.CameraPlay);
			return false;
		}
		List<Rail> rails = railGroups.rails;
		if (rails == null || rails.Count == 0)
		{
			MJLog.LogError("RailTrackComponent.BindByGroupId rails is null or empty, groupId={0}", groupId, ELogModule.CameraPlay);
			return false;
		}
		if (railIndex < 0 || railIndex >= rails.Count)
		{
			railIndex = Mathf.Clamp(railIndex, 0, rails.Count - 1);
		}
		EnsureRuntimeRail();
		if (m_RuntimeRail == null)
		{
			return false;
		}
		m_RuntimeRail.SetConfig(rails.get_Item(railIndex), railGroups.position, railGroups.rotation);
		return true;
	}

	public void BindExternal(RuntimeRail externalRail)
	{
		ReleaseRuntimeRail();
		ReleaseRailConfig();
		m_RuntimeRail = externalRail;
		m_RailCreatedByMe = false;
	}

	public void SetEnable(bool isEnable)
	{
		m_Enabled = isEnable;
		if (isEnable)
		{
			if (m_Ctx != null)
			{
				m_Ctx.TrackOverride = true;
			}
			return;
		}
		m_TransitionRunning = false;
		if (m_Ctx != null)
		{
			m_Ctx.TrackOverride = false;
		}
	}

	public void Start(float progress = 0f)
	{
		if (m_RuntimeRail != null)
		{
			m_RuntimeRail.Start(progress);
		}
	}

	public void Stop()
	{
		if (m_RuntimeRail != null)
		{
			m_RuntimeRail.Stop();
			m_Paused = false;
		}
	}

	public void Pause()
	{
		m_Paused = true;
	}

	public void Resume()
	{
		m_Paused = false;
	}

	public void SetSpeedRatio(float ratio)
	{
		m_SpeedRatio = ratio;
	}

	public void SetOffset(Vector3 offset)
	{
		m_Offset = offset;
	}

	public void SetViewDirection(ERailViewDirection direction)
	{
		switch (direction)
		{
		case ERailViewDirection.Left:
			m_ViewDirectionOffset = Quaternion.Euler(0f, -90f, 0f);
			break;
		case ERailViewDirection.Right:
			m_ViewDirectionOffset = Quaternion.Euler(0f, 90f, 0f);
			break;
		case ERailViewDirection.Up:
			m_ViewDirectionOffset = Quaternion.Euler(-90f, 0f, 0f);
			break;
		case ERailViewDirection.Down:
			m_ViewDirectionOffset = Quaternion.Euler(90f, 0f, 0f);
			break;
		case ERailViewDirection.Back:
			m_ViewDirectionOffset = Quaternion.Euler(0f, 180f, 0f);
			break;
		default:
			m_ViewDirectionOffset = Quaternion.identity;
			break;
		}
	}

	public Vector3 GetPositionAtProgress(float progress)
	{
		if (m_RuntimeRail == null)
		{
			return Vector3.zero;
		}
		return m_RuntimeRail.GetCurrentPosition(progress, m_Offset);
	}

	public Quaternion GetRotationAtProgress(float progress)
	{
		if (m_RuntimeRail == null)
		{
			return Quaternion.identity;
		}
		return m_RuntimeRail.GetRMFRotationAtProgress(progress) * m_ViewDirectionOffset;
	}

	public void SyncDistance(float distance)
	{
		if (m_RuntimeRail != null)
		{
			m_RuntimeRail.SyncDistance(distance);
		}
	}

	public void StartTransition(Vector3 targetPosition, Quaternion targetRotation, float time, MyCurve curve = null)
	{
		if (m_RuntimeRail != null)
		{
			m_TransitionRunning = true;
			m_TransitionTime = Mathf.Max(0.0001f, time);
			m_TransitionRemain = 0f;
			m_TransitionCurve = curve ?? MyCurve.easeInOutSine;
			m_TransitionStartPosition = currentPosition;
			m_TransitionStartRotation = currentRotation;
			m_OPosition = m_TransitionStartPosition;
			m_TPosition = targetPosition;
			m_ORotation = m_TransitionStartRotation;
			m_TRotation = targetRotation;
		}
	}

	public void StopTransition()
	{
		m_TransitionRunning = false;
	}

	public int GetRailCount()
	{
		return (m_RailConfig?.railGroups?.rails)?.Count ?? 0;
	}

	public float GetCurrentSpeed()
	{
		return m_RuntimeRail?.GetCurrentSpeed() ?? 0f;
	}

	public float GetCurrentRadius()
	{
		return m_RuntimeRail?.GetCurrentRadius() ?? 0f;
	}

	public Vector3 GetRailVelocity(float deltaTime, float speedRatio)
	{
		if (m_RuntimeRail == null)
		{
			return Vector3.zero;
		}
		return m_RuntimeRail.GetRailVelocity(deltaTime, speedRatio, m_Offset);
	}

	public override void WorldUpdate(float dt)
	{
		base.WorldUpdate(dt);
		if (m_Enabled && m_RuntimeRail != null)
		{
			if (!m_Paused)
			{
				m_RuntimeRail.UpdateTime(dt, m_Offset, m_SpeedRatio);
			}
			UpdateTransition(dt);
			ApplyToCamera();
		}
	}

	private void ApplyToCamera()
	{
		if (m_Ctx != null)
		{
			m_Ctx.CurrentPosition = transitionPosition;
			m_Ctx.CurrentRotation = transitionRotation;
			return;
		}
		CinemachineVirtualCamera cinemachineVirtualCamera = m_Owner?.cineMachineCamera;
		if (!(cinemachineVirtualCamera == null))
		{
			cinemachineVirtualCamera.transform.SetPositionAndRotation(transitionPosition, transitionRotation);
		}
	}

	private void UpdateTransition(float dt)
	{
		if (m_TransitionRunning)
		{
			m_TransitionRemain += dt;
			if (m_TransitionRemain >= m_TransitionTime)
			{
				m_OPosition = m_TPosition;
				m_ORotation = m_TRotation;
				m_TransitionRunning = false;
			}
			else
			{
				float num = m_TransitionRemain / m_TransitionTime;
				MyFloat myFloat = m_TransitionCurve.Evaluate(num);
				m_OPosition = Vector3.Lerp(m_TransitionStartPosition, m_TPosition, myFloat);
				m_ORotation = Quaternion.Slerp(m_TransitionStartRotation, m_TRotation, myFloat);
			}
		}
	}

	public override void OnExit()
	{
		base.OnExit();
		Cleanup();
	}

	public override void Dispose()
	{
		base.Dispose();
		Cleanup();
	}

	private void Cleanup()
	{
		m_Paused = false;
		m_TransitionRunning = false;
		m_Enabled = false;
		if (m_Ctx != null)
		{
			m_Ctx.TrackOverride = false;
		}
		ReleaseRuntimeRail();
		ReleaseRailConfig();
	}

	private bool LoadRailConfig(int groupId)
	{
		if (groupId == m_CurrentGroupId && m_RailConfig != null)
		{
			return true;
		}
		ReleaseRailConfig();
		string railConfigAssetPath = RailRuntimeUtil.GetRailConfigAssetPath(groupId);
		m_RailConfigLoadOperation = AssetManager.Instance.LoadAssetSync<RailConfig>(railConfigAssetPath, EAssetOperationModule.World);
		if (!m_RailConfigLoadOperation.Success)
		{
			MJLog.LogError("RailTrackComponent.LoadRailConfig load failed, groupId={0} assetPath={1}", groupId, railConfigAssetPath, ELogModule.CameraPlay);
			return false;
		}
		m_RailConfig = m_RailConfigLoadOperation.GetAsset<RailConfig>();
		if (m_RailConfig == null)
		{
			MJLog.LogError("RailTrackComponent.LoadRailConfig asset is null after load, groupId={0} assetPath={1}", groupId, railConfigAssetPath, ELogModule.CameraPlay);
			return false;
		}
		m_CurrentGroupId = groupId;
		return true;
	}

	private void ReleaseRuntimeRail()
	{
		if (m_RailCreatedByMe && m_RuntimeRail != null)
		{
			m_RuntimeRail.ClearData();
		}
		m_RuntimeRail = null;
		m_RailCreatedByMe = false;
	}

	private void ReleaseRailConfig()
	{
		if (m_RailConfigLoadOperation.IsValid)
		{
			m_RailConfigLoadOperation.Dispose();
		}
		m_RailConfigLoadOperation = default;
		m_RailConfig = null;
		m_CurrentGroupId = -1;
	}

	private void EnsureRuntimeRail()
	{
		if (m_RuntimeRail == null)
		{
			m_RuntimeRail = new RuntimeRail();
			m_RuntimeRail.alwaysNotifyCompleted = true;
			m_RailCreatedByMe = true;
		}
	}
}
