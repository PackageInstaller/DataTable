using System;
using System.Threading;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public sealed class AOICameraViewSnapshot
{
	private const int PLANE_COUNT = 6;

	private readonly Plane[] m_Planes0 = new Plane[6];

	private readonly Plane[] m_Planes1 = new Plane[6];

	private readonly Plane[] m_TempPlanes = new Plane[6];

	private CameraViewData m_Data0;

	private CameraViewData m_Data1;

	private int m_ReadIndex;

	private bool UseExpandedFrustum { get; set; } = true;

	private float ExpandYawDeg { get; set; } = 30f;

	public AOICameraViewSnapshot()
	{
		m_Data0 = new CameraViewData(m_Planes0, Vector3.zero, Vector3.forward);
		m_Data1 = new CameraViewData(m_Planes1, Vector3.zero, Vector3.forward);
		m_ReadIndex = 0;
	}

	public AOICameraViewSnapshot(CameraViewData data1)
	{
		m_Data1 = data1;
	}

	public void UpdateFromCamera(Camera cam)
	{
		if (!(cam == null))
		{
			int num = ((Volatile.Read(ref m_ReadIndex) == 0) ? 1 : 0);
			Plane[] array = ((num == 0) ? m_Planes0 : m_Planes1);
			Plane[] tempPlanes = m_TempPlanes;
			if (!UseExpandedFrustum)
			{
				GeometryUtility.CalculateFrustumPlanes(cam, tempPlanes);
			}
			else
			{
				GeometryUtility.CalculateFrustumPlanes(BuildExpandedWorldToProj(cam, ExpandYawDeg), tempPlanes);
			}
			for (int i = 0; i < 6; i++)
			{
				array[i] = tempPlanes[i];
			}
			Vector3 position = cam.transform.position;
			Vector3 forward = cam.transform.forward;
			if (num == 0)
			{
				m_Data0 = new CameraViewData(m_Planes0, position, forward);
			}
			else
			{
				m_Data1 = new CameraViewData(m_Planes1, position, forward);
			}
			Volatile.Write(ref m_ReadIndex, num);
		}
	}

	private static Matrix4x4 BuildExpandedWorldToProj(Camera cam, float expandYawDeg)
	{
		Matrix4x4 projectionMatrix = cam.projectionMatrix;
		Matrix4x4 worldToCameraMatrix = cam.worldToCameraMatrix;
		float m = projectionMatrix.m00;
		if (m > 1E-06f)
		{
			float a = 2f * Mathf.Atan(1f / m) + expandYawDeg * 2f * (MathF.PI / 180f);
			a = Mathf.Min(a, MathF.PI * 179f / 180f);
			float m2 = 1f / Mathf.Tan(a * 0.5f);
			projectionMatrix.m00 = m2;
		}
		return projectionMatrix * worldToCameraMatrix;
	}

	public CameraViewData GetForWorker()
	{
		if (Volatile.Read(ref m_ReadIndex) != 0)
		{
			return m_Data1;
		}
		return m_Data0;
	}
}
