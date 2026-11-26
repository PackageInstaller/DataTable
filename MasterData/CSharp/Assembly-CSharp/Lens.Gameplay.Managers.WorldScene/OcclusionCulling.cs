using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

[RequireComponent(typeof(Camera))]
public class OcclusionCulling : MonoBehaviour
{
	public enum CullEvent
	{
		OnPrecull,
		OnPrecullAndRestoreOnPostRender,
		LateUpdate
	}

	public float m_CullTestDelay = 0.5f;

	public float m_IgnoreDistance = 100f;

	public int m_MaxOccluderCount = 6;

	public CullEvent m_CullEvent;

	public float m_OccludeeRange;

	public bool m_VREnable;

	public float m_LodSwitchDistance;

	private Camera m_Camera;

	private static List<Occluder> m_Occluder = new List<Occluder>();

	private static List<Occludee> m_Occludee = new List<Occludee>();

	private static OcclusionCulling m_rtOcclusionCulling = null;

	private static int m_OccluderUpdateSeq = 1;

	private static int m_OccludeeUpdateSeq = 1;

	private Matrix4x4 m_LastLocalToWorld = Matrix4x4.identity;

	private Vector3 m_CheckPosition;

	private Vector3 m_CameraPosition;

	private int m_CheckOccluderSeq;

	private Occluder[] m_OccluderInDistance;

	private Occluder[] m_ActiveOccluder = new Occluder[32];

	private int[] m_OverlapMask = new int[32];

	private Rect[] m_RectOccluer = new Rect[32];

	private static Vector3[] _frustumCorners = new Vector3[4];

	private Matrix4x4 m_ViewLeft;

	private Matrix4x4 m_ViewRight;

	private Matrix4x4 m_ViewMono;

	private static float[] _viewboundelement = new float[6];

	private float[] m_ViewFrustumElement;

	private static readonly int[] _frustum = new int[18]
	{
		0, 1, 5, 2, 3, 7, 3, 0, 4, 1,
		2, 6, 0, 2, 1, 4, 5, 6
	};

	private void Awake()
	{
		m_Camera = GetComponent<Camera>();
		m_rtOcclusionCulling = this;
	}

	public static void AddOccluder(Occluder occ)
	{
		m_Occluder.Add(occ);
		m_OccluderUpdateSeq++;
	}

	public static void RemoveOccluder(Occluder occ)
	{
		m_Occluder.Remove(occ);
		m_OccluderUpdateSeq++;
	}

	public static void AddOccludee(Occludee occ)
	{
		m_Occludee.Add(occ);
		m_OccludeeUpdateSeq++;
	}

	public static void RemoveOccludee(Occludee occ)
	{
		m_Occludee.Remove(occ);
		m_OccludeeUpdateSeq++;
	}

	private bool Changed()
	{
		Matrix4x4 matrix4x = m_Camera.transform.localToWorldMatrix * m_Camera.projectionMatrix;
		if (matrix4x != m_LastLocalToWorld)
		{
			m_LastLocalToWorld = matrix4x;
			return true;
		}
		return false;
	}

	public void Reset()
	{
		m_OccluderInDistance = null;
	}

	private void OnEnable()
	{
		if (m_Camera == null)
		{
			enabled = false;
		}
	}

	private void OnDisable()
	{
		for (int i = 0; i < m_Occludee.Count; i++)
		{
			m_Occludee.get_Item(i).ResetVisible();
		}
	}

	public static float IgnoreDistance(float[] boundselement, Vector3 forward, float plane_d, float distance)
	{
		float num = boundselement[(forward.x < 0f) ? 1u : 0u] * forward.x + boundselement[(forward.y < 0f) ? 3 : 2] * forward.y + boundselement[(forward.z < 0f) ? 5 : 4] * forward.z - plane_d;
		if (num > distance)
		{
			return -1f;
		}
		if (boundselement[(forward.x > 0f) ? 1u : 0u] * forward.x + boundselement[(forward.y > 0f) ? 3 : 2] * forward.y + boundselement[(forward.z > 0f) ? 5 : 4] * forward.z - plane_d < 0f)
		{
			return -1f;
		}
		if (!(num < 0f))
		{
			return num;
		}
		return 0f;
	}

	private Occluder[] UpdateOccluderInDistanceList(Vector3 pos)
	{
		float num = m_IgnoreDistance * 0.25f;
		if (m_OccluderInDistance == null || m_CheckOccluderSeq != m_OccluderUpdateSeq || Mathf.Abs(m_CheckPosition.x - pos.x) >= num || Mathf.Abs(m_CheckPosition.y - pos.y) >= num || Mathf.Abs(m_CheckPosition.z - pos.z) >= num)
		{
			m_CheckOccluderSeq = m_OccluderUpdateSeq;
			m_CheckPosition = pos;
			List<Occluder> list = new List<Occluder>(m_Occluder.Count);
			float distance = m_IgnoreDistance + num;
			for (int i = 0; i < m_Occluder.Count; i++)
			{
				if (!m_Occluder.get_Item(i).IsStatic() || !TestAABBOutOfRange(m_Occluder.get_Item(i).GetBounds(), pos, distance))
				{
					list.Add(m_Occluder.get_Item(i));
				}
			}
			m_OccluderInDistance = list.ToArray();
		}
		return m_OccluderInDistance;
	}

	public bool CheckLodDistance(float[] boundselement, bool fade, float distance)
	{
		if (distance == 0f || m_LodSwitchDistance == 0f)
		{
			distance = m_LodSwitchDistance;
		}
		if (distance != 0f)
		{
			return TestAABBOutOfRange(boundselement, m_CameraPosition, fade ? (distance * 1.01f) : distance);
		}
		return false;
	}

	public bool IsOccludeeeInDistance(float[] boundselement)
	{
		if (m_OccludeeRange != 0f && TestAABBOutOfRange(boundselement, m_CameraPosition, m_OccludeeRange))
		{
			return false;
		}
		return true;
	}

	private static bool TestAABBOutOfRange(float[] boundselement, Vector3 pos, float distance)
	{
		if (distance < pos.x - boundselement[1] || distance < pos.y - boundselement[3] || distance < pos.z - boundselement[5])
		{
			return true;
		}
		if (boundselement[0] - pos.x > distance || boundselement[2] - pos.y > distance || boundselement[4] - pos.z > distance)
		{
			return true;
		}
		return false;
	}

	private static void CalculateFrustumBounds(float[] boundselement, Camera camera)
	{
		Vector3[] frustumCorners = _frustumCorners;
		Matrix4x4 localToWorldMatrix = camera.transform.localToWorldMatrix;
		camera.CalculateFrustumCorners(new Rect(0f, 0f, 1f, 1f), camera.farClipPlane, Camera.MonoOrStereoscopicEye.Mono, frustumCorners);
		SetBounds(boundselement, frustumCorners, localToWorldMatrix);
		camera.CalculateFrustumCorners(new Rect(0f, 0f, 1f, 1f), camera.nearClipPlane, Camera.MonoOrStereoscopicEye.Mono, frustumCorners);
		Encapsulate(boundselement, frustumCorners, localToWorldMatrix);
	}

	public static Rect ExpandRect(Rect rect1, Rect rect2)
	{
		float num = Mathf.Min(rect1.xMin, rect2.xMin);
		float num2 = Mathf.Min(rect1.yMin, rect2.yMin);
		return new Rect(num, num2, Mathf.Max(rect1.xMax, rect2.xMax) - num, Mathf.Max(rect1.yMax, rect2.yMax) - num2);
	}

	public static Rect CalcRect(Matrix4x4 m, float[] boundselement)
	{
		float num = boundselement[0] * m.m30 + boundselement[2] * m.m31 + boundselement[4] * m.m32 + m.m33;
		float num2 = (boundselement[0] * m.m00 + boundselement[2] * m.m01 + boundselement[4] * m.m02 + m.m03) / num;
		float num3 = (boundselement[0] * m.m00 + boundselement[2] * m.m01 + boundselement[4] * m.m02 + m.m03) / num;
		float num5;
		float num4 = (num5 = num2);
		float num7;
		float num6 = (num7 = num3);
		for (int i = 1; i < 8; i++)
		{
			int num8 = (((i & 1) != 0) ? 1 : 0);
			int num9 = (((i & 2) == 0) ? 2 : 3);
			int num10 = (((i & 4) == 0) ? 4 : 5);
			num = boundselement[num8] * m.m30 + boundselement[num9] * m.m31 + boundselement[num10] * m.m32 + m.m33;
			num2 = (boundselement[num8] * m.m00 + boundselement[num9] * m.m01 + boundselement[num10] * m.m02 + m.m03) / num;
			num3 = (boundselement[num8] * m.m00 + boundselement[num9] * m.m01 + boundselement[num10] * m.m02 + m.m03) / num;
			if (num2 < num4)
			{
				num4 = num2;
			}
			if (num2 > num5)
			{
				num5 = num2;
			}
			if (num3 < num6)
			{
				num6 = num3;
			}
			if (num3 > num7)
			{
				num7 = num3;
			}
		}
		return new Rect(num4, num6, num5 - num4, num7 - num6);
	}

	private void LateUpdate()
	{
		if (m_CullEvent == CullEvent.LateUpdate)
		{
			CullScene();
		}
	}

	private void OnPreCull()
	{
		if (m_CullEvent == CullEvent.OnPrecull || m_CullEvent == CullEvent.OnPrecullAndRestoreOnPostRender)
		{
			CullScene();
		}
	}

	private void CullScene()
	{
		if (m_Occludee.Count == 0)
		{
			return;
		}
		bool cameraChanged = Changed();
		float[] viewboundelement = _viewboundelement;
		Plane[] array6;
		int i;
		if (m_VREnable)
		{
			Matrix4x4 matrix4x = m_Camera.GetStereoViewMatrix(Camera.StereoscopicEye.Left).inverse * Matrix4x4.Scale(new Vector3(1f, 1f, -1f));
			Matrix4x4 matrix4x2 = m_Camera.GetStereoViewMatrix(Camera.StereoscopicEye.Right).inverse * Matrix4x4.Scale(new Vector3(1f, 1f, -1f));
			Matrix4x4 matrix4x3 = m_Camera.transform.worldToLocalMatrix * matrix4x;
			Matrix4x4 matrix4x4 = m_Camera.transform.worldToLocalMatrix * matrix4x2;
			Vector3[] array = new Vector3[4];
			Vector3[] array2 = new Vector3[4];
			Vector3[] array3 = new Vector3[4];
			Vector3[] array4 = new Vector3[4];
			m_Camera.CalculateFrustumCorners(new Rect(0f, 0f, 1f, 1f), m_Camera.nearClipPlane, Camera.MonoOrStereoscopicEye.Left, array);
			m_Camera.CalculateFrustumCorners(new Rect(0f, 0f, 1f, 1f), m_Camera.farClipPlane, Camera.MonoOrStereoscopicEye.Left, array2);
			m_Camera.CalculateFrustumCorners(new Rect(0f, 0f, 1f, 1f), m_Camera.nearClipPlane, Camera.MonoOrStereoscopicEye.Right, array3);
			m_Camera.CalculateFrustumCorners(new Rect(0f, 0f, 1f, 1f), m_Camera.farClipPlane, Camera.MonoOrStereoscopicEye.Right, array4);
			for (i = 0; i < 4; i++)
			{
				array[i] = matrix4x3.MultiplyPoint3x4(array[i]);
				array2[i] = matrix4x3.MultiplyPoint3x4(array2[i]);
				array3[i] = matrix4x4.MultiplyPoint3x4(array3[i]);
				array4[i] = matrix4x4.MultiplyPoint3x4(array4[i]);
			}
			Vector3[] array5 = new Vector3[8]
			{
				transform.TransformPoint(new Vector3(Mathf.Min(array[0].x, array3[0].x), Mathf.Min(array[0].y, array3[0].y), array[0].z)),
				transform.TransformPoint(new Vector3(Mathf.Min(array[1].x, array3[1].x), Mathf.Max(array[1].y, array3[1].y), array[1].z)),
				transform.TransformPoint(new Vector3(Mathf.Max(array[2].x, array3[2].x), Mathf.Max(array[2].y, array3[2].y), array[2].z)),
				transform.TransformPoint(new Vector3(Mathf.Max(array[3].x, array3[3].x), Mathf.Min(array[3].y, array3[3].y), array[3].z)),
				transform.TransformPoint(new Vector3(Mathf.Min(array2[0].x, array4[0].x), Mathf.Min(array2[0].y, array4[0].y), array2[0].z)),
				transform.TransformPoint(new Vector3(Mathf.Min(array2[1].x, array4[1].x), Mathf.Max(array2[1].y, array4[1].y), array2[1].z)),
				transform.TransformPoint(new Vector3(Mathf.Max(array2[2].x, array4[2].x), Mathf.Max(array2[2].y, array4[2].y), array2[2].z)),
				transform.TransformPoint(new Vector3(Mathf.Max(array2[3].x, array4[3].x), Mathf.Min(array2[3].y, array4[3].y), array2[3].z))
			};
			array6 = CalculateFrustumPlanes(array5);
			SetBounds(viewboundelement, array5);
		}
		else
		{
			array6 = GeometryUtility.CalculateFrustumPlanes(m_Camera);
			CalculateFrustumBounds(viewboundelement, m_Camera);
		}
		Matrix4x4 identity = Matrix4x4.identity;
		identity.m00 = (identity.m11 = (identity.m03 = (identity.m13 = 0.5f)));
		Vector3 campos;
		Vector3 campos2;
		if (m_VREnable)
		{
			Matrix4x4 stereoViewMatrix = m_Camera.GetStereoViewMatrix(Camera.StereoscopicEye.Left);
			Matrix4x4 stereoViewMatrix2 = m_Camera.GetStereoViewMatrix(Camera.StereoscopicEye.Right);
			campos = stereoViewMatrix.inverse.MultiplyPoint3x4(Vector3.zero);
			campos2 = stereoViewMatrix2.inverse.MultiplyPoint3x4(Vector3.zero);
			m_ViewLeft = identity * m_Camera.GetStereoProjectionMatrix(Camera.StereoscopicEye.Left) * stereoViewMatrix;
			m_ViewRight = identity * m_Camera.GetStereoProjectionMatrix(Camera.StereoscopicEye.Right) * stereoViewMatrix2;
		}
		else
		{
			campos = (campos2 = m_Camera.transform.position);
			m_ViewMono = identity * m_Camera.projectionMatrix * m_Camera.worldToCameraMatrix;
		}
		m_CameraPosition = m_Camera.transform.position;
		Occluder[] array7 = UpdateOccluderInDistanceList(m_CameraPosition);
		Vector3 forward = m_Camera.transform.forward;
		float plane_d = Vector3.Dot(forward, m_Camera.transform.position);
		List<int> list = new List<int>(array7.Length);
		Occluder[] array8 = new Occluder[array7.Length];
		float[] distance = new float[array7.Length];
		int num = 0;
		float num2 = 0f;
		bool flag = true;
		for (i = 0; i < array7.Length; i++)
		{
			Occluder occluder = array7[i];
			float num3 = IgnoreDistance(occluder.GetBounds(), forward, plane_d, m_IgnoreDistance);
			if (num3 < 0f)
			{
				array7[num++] = occluder;
				continue;
			}
			int count = list.Count;
			list.Add(count);
			array8[count] = m_OccluderInDistance[i];
			distance[count] = num3;
			if (num3 < num2)
			{
				flag = false;
			}
			num2 = num3;
		}
		if (!flag)
		{
			list.Sort((int num9, int num10) => distance[num9].CompareTo(distance[num10]));
		}
		int num4 = 0;
		int num5 = ((m_MaxOccluderCount == 0) ? 31 : Mathf.Min(31, m_MaxOccluderCount));
		for (i = 0; i < list.Count; i++)
		{
			if (num4 >= num5)
			{
				break;
			}
			Occluder occluder2 = array8[list.get_Item(i)];
			array7[num++] = occluder2;
			if (occluder2.MakeFrustum(m_Camera, array6, m_VREnable, m_VREnable ? m_ViewLeft : m_ViewMono, m_ViewRight, campos, campos2, cameraChanged))
			{
				float[] bounds = occluder2.GetBounds();
				int num6;
				for (num6 = 0; num6 < num4 && !m_ActiveOccluder[num6].CullTest(bounds); num6++)
				{
				}
				if (num6 == num4)
				{
					m_ActiveOccluder[num4] = occluder2;
					num4++;
				}
			}
		}
		for (; i < list.Count; i++)
		{
			array7[num++] = array8[list.get_Item(i)];
		}
		for (i = 0; i < num4; i++)
		{
			float[] bounds2 = m_ActiveOccluder[i].GetBounds();
			if (m_VREnable)
			{
				m_RectOccluer[i] = ExpandRect(CalcRect(m_ViewLeft, bounds2), CalcRect(m_ViewRight, bounds2));
			}
			else
			{
				m_RectOccluer[i] = CalcRect(m_ViewMono, bounds2);
			}
		}
		for (i = 0; i < num4; i++)
		{
			int num7 = 0;
			for (int num8 = i + 1; num8 < num4; num8++)
			{
				if (m_RectOccluer[i].Overlaps(m_RectOccluer[num8]))
				{
					num7 |= 1 << num8;
				}
			}
			m_OverlapMask[i] = num7;
		}
		if (num4 < m_ActiveOccluder.Length)
		{
			m_ActiveOccluder[num4] = null;
		}
		m_ViewFrustumElement = Occluder.GetPlaneElement(array6);
		for (i = 0; i < m_Occludee.Count; i++)
		{
			m_Occludee.get_Item(i).UpdateOcclusion(this, m_ViewFrustumElement, viewboundelement, m_CullTestDelay);
		}
	}

	public bool CullTest(Bounds bounds)
	{
		if (m_ViewFrustumElement == null)
		{
			return false;
		}
		float[] boundelement = new float[6]
		{
			bounds.min.x,
			bounds.max.x,
			bounds.min.y,
			bounds.max.y,
			bounds.min.z,
			bounds.max.z
		};
		if (!Occludee.TestPlanesAABB(m_ViewFrustumElement, boundelement))
		{
			return true;
		}
		return CullTest(boundelement);
	}

	public bool CullTest(float[] boundelement)
	{
		for (int i = 0; i < m_ActiveOccluder.Length && m_ActiveOccluder[i] != null; i++)
		{
			int num = m_OverlapMask[i];
			if (num == 0)
			{
				if (m_ActiveOccluder[i].CullTest(boundelement))
				{
					return true;
				}
				continue;
			}
			int num2 = m_ActiveOccluder[i].CullTestWithClip(boundelement);
			if (num2 == -1)
			{
				return true;
			}
			if (num2 < 0)
			{
				continue;
			}
			if (m_VREnable)
			{
				Rect rect = CalcRect(m_ViewLeft, boundelement);
				Rect rect2 = CalcRect(m_ViewRight, boundelement);
				int rectstate = (m_ActiveOccluder[i].ClipRect(ref rect, num2, extra: false) ? 1 : 0) | (m_ActiveOccluder[i].ClipRect(ref rect2, num2, extra: true) ? 2 : 0);
				for (i++; i < m_ActiveOccluder.Length && m_ActiveOccluder[i] != null; i++)
				{
					if ((num & (1 << i)) != 0 && (((rectstate & 1) != 0 && m_RectOccluer[i].Overlaps(rect)) || ((rectstate & 2) != 0 && m_RectOccluer[i].Overlaps(rect2))) && m_ActiveOccluder[i].CullTestWithClip(boundelement, ref rect, ref rect2, ref rectstate) == -1)
					{
						return true;
					}
				}
			}
			else
			{
				Rect rect3 = CalcRect(m_ViewMono, boundelement);
				m_ActiveOccluder[i].ClipRect(ref rect3, num2, extra: false);
				for (i++; i < m_ActiveOccluder.Length && m_ActiveOccluder[i] != null; i++)
				{
					if ((num & (1 << i)) != 0 && m_RectOccluer[i].Overlaps(rect3) && m_ActiveOccluder[i].CullTestWithClip(boundelement, ref rect3) == -1)
					{
						return true;
					}
				}
			}
			return false;
		}
		return false;
	}

	private void OnPostRender()
	{
		if (m_CullEvent == CullEvent.OnPrecullAndRestoreOnPostRender)
		{
			for (int i = 0; i < m_Occludee.Count; i++)
			{
				m_Occludee.get_Item(i).ResetVisible();
			}
		}
	}

	private static Plane[] CalculateFrustumPlanes(Transform transform, Vector3[] nearCorner, Vector3[] farCorner)
	{
		Vector3[] array = new Vector3[8];
		for (int i = 0; i < 4; i++)
		{
			array[i] = transform.TransformPoint(nearCorner[i]);
			array[i + 4] = transform.TransformPoint(farCorner[i]);
		}
		return CalculateFrustumPlanes(array);
	}

	private static Plane[] CalculateFrustumPlanes(Vector3[] vtx)
	{
		Plane[] array = new Plane[6];
		int num = 0;
		int num2 = 0;
		while (num < 6)
		{
			array[num] = new Plane(vtx[_frustum[num2]], vtx[_frustum[num2 + 1]], vtx[_frustum[num2 + 2]]);
			num++;
			num2 += 3;
		}
		return array;
	}

	private static void SetBounds(float[] boundselement, Bounds bounds)
	{
		Vector3 min = bounds.min;
		Vector3 max = bounds.max;
		boundselement[0] = min.x;
		boundselement[1] = max.x;
		boundselement[2] = min.y;
		boundselement[3] = max.y;
		boundselement[4] = min.z;
		boundselement[5] = max.z;
	}

	public static void SetBounds(float[] boundselement, Vector3[] vertex, Matrix4x4 localToWorld)
	{
		Vector3 vector = localToWorld.MultiplyPoint3x4(vertex[0]);
		boundselement[0] = (boundselement[1] = vector.x);
		boundselement[2] = (boundselement[3] = vector.y);
		boundselement[4] = (boundselement[5] = vector.z);
		Encapsulate(boundselement, vertex, localToWorld, 1, vertex.Length - 1);
	}

	public static void Encapsulate(float[] boundselement, Vector3[] vertex, Matrix4x4 localToWorld)
	{
		Encapsulate(boundselement, vertex, localToWorld, 0, vertex.Length);
	}

	private static void Encapsulate(float[] boundselement, Vector3[] vertex, Matrix4x4 localToWorld, int off, int len)
	{
		for (int i = off; i < off + len; i++)
		{
			Vector3 vector = localToWorld.MultiplyPoint3x4(vertex[i]);
			if (vector.x < boundselement[0])
			{
				boundselement[0] = vector.x;
			}
			if (vector.x > boundselement[1])
			{
				boundselement[1] = vector.x;
			}
			if (vector.y < boundselement[2])
			{
				boundselement[2] = vector.y;
			}
			if (vector.y > boundselement[3])
			{
				boundselement[3] = vector.y;
			}
			if (vector.z < boundselement[4])
			{
				boundselement[4] = vector.z;
			}
			if (vector.z > boundselement[5])
			{
				boundselement[5] = vector.z;
			}
		}
	}

	private static void SetBounds(float[] boundselement, Vector3[] vertex)
	{
		Vector3 vector = vertex[0];
		boundselement[0] = (boundselement[1] = vector.x);
		boundselement[2] = (boundselement[3] = vector.y);
		boundselement[4] = (boundselement[5] = vector.z);
		for (int i = 1; i < vertex.Length; i++)
		{
			vector = vertex[i];
			if (vector.x < boundselement[0])
			{
				boundselement[0] = vector.x;
			}
			if (vector.x > boundselement[1])
			{
				boundselement[1] = vector.x;
			}
			if (vector.y < boundselement[2])
			{
				boundselement[2] = vector.y;
			}
			if (vector.y > boundselement[3])
			{
				boundselement[3] = vector.y;
			}
			if (vector.z < boundselement[4])
			{
				boundselement[4] = vector.z;
			}
			if (vector.z > boundselement[5])
			{
				boundselement[5] = vector.z;
			}
		}
	}
}
