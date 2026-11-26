using Unity.Collections;
using UnityEngine;

namespace AzurEngine.Streamix.Culling;

public class SceneViewport
{
	public int id;

	public Frustum frustum;

	private Plane[] m_Planes;

	private FixedList128Bytes<Plane> m_PackedPlanes;

	public SceneViewport(int id)
	{
		this.id = id;
		m_Planes = new Plane[6];
		m_PackedPlanes = default;
		for (int i = 0; i < 6; i++)
		{
			m_PackedPlanes.AddNoResize(in m_Planes[i]);
		}
		frustum = new Frustum(in m_PackedPlanes);
	}

	public void SyncCameraInfo(Camera camera)
	{
		GeometryUtility.CalculateFrustumPlanes(camera, m_Planes);
		for (int i = 0; i < 6; i++)
		{
			m_PackedPlanes.set_Item(i, m_Planes[i]);
		}
		frustum.SyncPlanes(in m_PackedPlanes);
	}

	public void SyncMainShadowCullingPlane(Light light, Vector3 tracePosition, int orthoSize, int near = -400, int far = 600)
	{
		Matrix4x4 inverse = Matrix4x4.TRS(tracePosition, light.transform.rotation, Vector3.one).inverse;
		GeometryUtility.CalculateFrustumPlanes(Matrix4x4.Ortho(-orthoSize, orthoSize, -orthoSize, orthoSize, near, far) * inverse, m_Planes);
		for (int i = 0; i < 6; i++)
		{
			m_PackedPlanes.set_Item(i, m_Planes[i]);
		}
		frustum.SyncPlanes(in m_PackedPlanes);
	}
}
