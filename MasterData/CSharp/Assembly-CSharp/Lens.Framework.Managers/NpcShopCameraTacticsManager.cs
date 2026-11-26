using Azur.Gameplay.Table;
using Cinemachine;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config.Base;
using UnityEngine;

namespace Lens.Framework.Managers;

public class NpcShopCameraTacticsManager : NewCameraTacticsBase
{
	private const float YawSyncThreshold = 0.01f;

	public const string CAMERA_PREFAB_PATH = "Program/Camera/pre_cinemachineVirtualNpcCamera.prefab";

	private int m_UnitId;

	private int m_ShopGroupId;

	private bool m_inited;

	private Vector3 m_offset;

	private float m_horizontal;

	private NpcEntity m_ListenedNpc;

	private bool m_IsCustomShopView;

	private CinemachinePOV m_CachedAim;

	private float m_LastSyncedYaw = float.NaN;

	public void SetNpcShopData(Transform targetTrans, int unitId, int shopGroupId)
	{
		StopListeningToNpcStateChange();
		m_UnitId = unitId;
		m_ShopGroupId = shopGroupId;
		m_IsCustomShopView = false;
		cineMachineCamera.Follow = targetTrans;
		cineMachineCamera.LookAt = targetTrans;
		ApplySettings();
	}

	public void SetCustomShopView(Transform targetTrans, int unitId, float fov, float cameraDistance, Vector3 trackedObjectOffset)
	{
		StopListeningToNpcStateChange();
		m_UnitId = unitId;
		m_ShopGroupId = 0;
		m_IsCustomShopView = true;
		cineMachineCamera.Follow = targetTrans;
		cineMachineCamera.LookAt = targetTrans;
		ApplySettings();
		LensSettings lens = cineMachineCamera.m_Lens;
		lens.FieldOfView = fov;
		cineMachineCamera.m_Lens = lens;
		CinemachineFramingTransposer cinemachineComponent = cineMachineCamera.GetCinemachineComponent<CinemachineFramingTransposer>();
		if (cinemachineComponent != null)
		{
			cinemachineComponent.m_CameraDistance = cameraDistance;
			cinemachineComponent.m_TrackedObjectOffset = trackedObjectOffset;
		}
		if (!IsNpcTurning() && cineMachineCamera.Follow != null)
		{
			ApplyCustomShopViewHorizontal(m_LastSyncedYaw = Mathf.Round(cineMachineCamera.Follow.rotation.eulerAngles.y * 100f) / 100f);
		}
	}

	private void ApplySettings()
	{
		if (cineMachineCamera == null || cineMachineCamera.Follow == null)
		{
			return;
		}
		ListenToNpcStateChange();
		CinemachineFramingTransposer cinemachineComponent = cineMachineCamera.GetCinemachineComponent<CinemachineFramingTransposer>();
		CinemachinePOV aim = GetAim();
		if (!m_inited)
		{
			m_inited = true;
			m_offset = cinemachineComponent.m_TrackedObjectOffset;
			m_horizontal = aim.m_HorizontalAxis.Value;
		}
		Vector3 offset = m_offset;
		offset.y = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(m_UnitId).fallowCamShift;
		if (m_ShopGroupId > 0)
		{
			TDShopGroup data = TDBaseTable<TDShopGroupTable, TDShopGroup, int>.GetData(m_ShopGroupId);
			if (data != null)
			{
				Vector3 vector = data.npcParam.ToVec3();
				offset.x += vector.x;
				offset.y += vector.y;
				offset.z += vector.z;
			}
		}
		cinemachineComponent.m_TrackedObjectOffset = offset;
		if (!IsNpcTurning())
		{
			ApplyHorizontalAngle();
		}
	}

	public override void LateUpdate()
	{
		base.LateUpdate();
		if (m_inited)
		{
			ApplyHorizontalAngle();
		}
	}

	private void ApplyHorizontalAngle()
	{
		if (cineMachineCamera == null || cineMachineCamera.Follow == null)
		{
			return;
		}
		float num = Mathf.Round(cineMachineCamera.Follow.rotation.eulerAngles.y * 100f) / 100f;
		if (Mathf.Abs(num - m_LastSyncedYaw) < 0.01f)
		{
			return;
		}
		m_LastSyncedYaw = num;
		if (m_IsCustomShopView)
		{
			ApplyCustomShopViewHorizontal(num);
			return;
		}
		CinemachinePOV aim = GetAim();
		if (!(aim == null))
		{
			AxisState horizontalAxis = aim.m_HorizontalAxis;
			horizontalAxis.Value = m_horizontal + num;
			aim.m_HorizontalAxis = horizontalAxis;
		}
	}

	private void ApplyCustomShopViewHorizontal(float npcYaw)
	{
		CinemachinePOV aim = GetAim();
		if (!(aim == null))
		{
			aim.m_HorizontalAxis.Value = npcYaw + 180f;
		}
	}

	private CinemachinePOV GetAim()
	{
		if (m_CachedAim == null && cineMachineCamera != null)
		{
			m_CachedAim = cineMachineCamera.GetCinemachineComponent<CinemachinePOV>();
		}
		return m_CachedAim;
	}

	private NpcEntity GetNpcEntity()
	{
		if (cineMachineCamera == null || cineMachineCamera.Follow == null)
		{
			return null;
		}
		ModelControl componentInParent = cineMachineCamera.Follow.GetComponentInParent<ModelControl>();
		if (componentInParent == null || componentInParent.entityId == 0)
		{
			return null;
		}
		return EntityManager.GetEntity(componentInParent.entityId)?.GetEntity<NpcEntity>();
	}

	private bool IsNpcTurning()
	{
		if (m_ListenedNpc?.state == null)
		{
			return false;
		}
		return m_ListenedNpc.state.currentFsmStateType == EFsmStateType.Turn;
	}

	private void ListenToNpcStateChange()
	{
		NpcEntity npcEntity = GetNpcEntity();
		if (npcEntity?.handler != null)
		{
			m_ListenedNpc = npcEntity;
			npcEntity.handler.onFsmStateChange.Add(OnNpcFsmStateChange);
		}
	}

	private void OnNpcFsmStateChange(EFsmStateType fromState, EFsmStateType toState)
	{
		if (fromState == EFsmStateType.Turn)
		{
			ApplyHorizontalAngle();
		}
	}

	private void StopListeningToNpcStateChange()
	{
		m_ListenedNpc?.handler?.onFsmStateChange.Remove(OnNpcFsmStateChange);
		m_ListenedNpc = null;
	}

	public override void Dispose()
	{
		StopListeningToNpcStateChange();
		base.Dispose();
	}

	public override void OnReset()
	{
		StopListeningToNpcStateChange();
		base.OnReset();
		m_inited = false;
		m_offset = Vector3.zero;
		m_horizontal = 0f;
		m_IsCustomShopView = false;
		m_CachedAim = null;
		m_LastSyncedYaw = float.NaN;
	}
}
