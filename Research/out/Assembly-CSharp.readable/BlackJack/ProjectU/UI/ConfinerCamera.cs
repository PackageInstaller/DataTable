using System;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using Cinemachine;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class ConfinerCamera : ManualCamera
{
	private Bounds m_localBounds;

	protected Vector3 m_defaultPosition;

	public Bounds localConfinerBounds => m_localBounds;

	public ConfinerCamera(GameObject p1)
		: base(p1)
	{
	}

	public override void InitializeDefaultValue()
	{
		m_cameraZoomDollyCart = m_virtualCamera.GetCinemachineComponent<CinemachineTrackedDolly>();
		if (null != m_cameraZoomDollyCart)
		{
			m_minZoomValue = 1f;
			m_maxZoomValue = 2f;
			float num = (m_cameraZoomDollyCart.m_PathPosition - m_cameraZoomDollyCart.m_Path.MinPos) / (m_cameraZoomDollyCart.m_Path.MaxPos - m_cameraZoomDollyCart.m_Path.MinPos);
			m_defaultZoomValue = (m_currentZoomValue = 1f + num);
			m_cameraZoomDollyCart.m_PositionUnits = CinemachinePathBase.PositionUnits.Normalized;
		}
		float fieldOfView = m_virtualCamera.m_Lens.FieldOfView;
		float num2 = 1.7777778f;
		float num3 = fieldOfView * ((float)Math.PI / 180f);
		float num4 = 2f * Mathf.Atan(Mathf.Tan(num3 / 2f) * num2);
		float num5 = (float)Screen.width / (float)Screen.height;
		float num6 = Mathf.Tan(num4 / 2f);
		float b = 2f * Mathf.Atan(num6 / num5) * 57.29578f;
		float a = Mathf.Max(fieldOfView, 40f);
		m_cameraFieldOfView = Mathf.Max(Mathf.Min(a, b), fieldOfView);
		m_virtualCamera.m_Lens.FieldOfView = m_cameraFieldOfView;
		Vector3 forward = m_virtualCamera.transform.forward;
		Vector3 right = m_virtualCamera.transform.right;
		Vector3 vector = m_root.transform.parent.InverseTransformDirection(forward);
		Vector3 vector2 = m_root.transform.parent.InverseTransformDirection(right);
		m_cameraRight = new Vector3(vector2.x, 0f, vector2.z).normalized;
		m_cameraForward = new Vector3(vector.x, 0f, vector.z).normalized;
		m_defaultPosition = (m_position = m_root.transform.localPosition);
		m_manualMoveSpeedFactor = CameraConstDefine.m_sceneCameraManualMoveSpeedFactor;
		m_autoMoveSpeed = CameraConstDefine.m_sceneCameraAutoMoveSpeed;
		m_startRotation = (m_targetRotation = (m_currentRotation = (m_defaultRotation = CameraConstDefine.m_sceneCameraDefaultRotation)));
	}

	public override void Initialize()
	{
		base.Initialize();
		m_cameraFollowMode = CameraFollowMode.Default;
		InitializeDefaultValue();
		UpdateLogicMapFieldRect();
	}

	public override void Enable()
	{
	}

	protected override void UpdateLogicMapFieldRect()
	{
		Bounds bounds = (m_localBounds = GetLocalConfinerBounds());
		m_logicSceneMapField = new Rect(bounds.min.x, bounds.min.z, bounds.size.x, bounds.size.z);
	}

	private Bounds GetLocalConfinerBounds()
	{
		CinemachineConfiner cinemachineConfiner = ((m_virtualCamera == null) ? null : m_virtualCamera.GetComponent<CinemachineConfiner>());
		if (cinemachineConfiner != null && m_root != null && null != cinemachineConfiner.m_BoundingVolume && cinemachineConfiner.m_BoundingVolume is BoxCollider)
		{
			BoxCollider boxCollider = cinemachineConfiner.m_BoundingVolume as BoxCollider;
			Vector3 center = boxCollider.transform.TransformPoint(boxCollider.center);
			Vector3 size = Vector3.Scale(boxCollider.size, boxCollider.transform.lossyScale);
			Bounds bounds = new Bounds(center, size);
			Vector3[] array = new Vector3[8]
			{
				bounds.center + new Vector3(0f - bounds.extents.x, 0f - bounds.extents.y, 0f - bounds.extents.z),
				bounds.center + new Vector3(bounds.extents.x, 0f - bounds.extents.y, 0f - bounds.extents.z),
				bounds.center + new Vector3(0f - bounds.extents.x, 0f - bounds.extents.y, bounds.extents.z),
				bounds.center + new Vector3(bounds.extents.x, 0f - bounds.extents.y, bounds.extents.z),
				bounds.center + new Vector3(0f - bounds.extents.x, bounds.extents.y, 0f - bounds.extents.z),
				bounds.center + new Vector3(bounds.extents.x, bounds.extents.y, 0f - bounds.extents.z),
				bounds.center + new Vector3(0f - bounds.extents.x, bounds.extents.y, bounds.extents.z),
				bounds.center + new Vector3(bounds.extents.x, bounds.extents.y, bounds.extents.z)
			};
			Vector3 center2 = m_root.transform.parent.InverseTransformPoint(array[0]);
			Bounds result = new Bounds(center2, Vector3.zero);
			for (int i = 1; i < array.Length; i++)
			{
				center2 = m_root.transform.parent.InverseTransformPoint(array[i]);
				result.Encapsulate(center2);
			}
			return result;
		}
		return new Bounds(Vector3.one * -15f, Vector3.one * 30f);
	}

	public override void Tick(float p1)
	{
		base.Tick(p1);
		if (MainCamera != null)
		{
			AudioPlayUtility.Set3DListener(MainCamera.transform.position, MainCamera.transform.rotation);
		}
	}

	public override void Reset()
	{
		base.Reset();
		m_currentZoomValue = m_defaultZoomValue;
		m_position = m_defaultPosition;
		ApplyCameraPosition();
	}
}
