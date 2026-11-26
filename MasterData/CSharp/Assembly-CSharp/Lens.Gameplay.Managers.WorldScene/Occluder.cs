using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

public class Occluder
{
	private enum CachedState
	{
		None,
		Visible,
		Invisible
	}

	private class Queue
	{
		public int v1;

		public int v2;

		public Vector3 sidedirection;
	}

	private static readonly int[] _box_edge = new int[48]
	{
		0, 4, 0, 1, 0, 1, 1, 3, 0, 2,
		3, 2, 0, 3, 2, 0, 4, 1, 1, 5,
		1, 2, 3, 7, 2, 3, 2, 6, 3, 4,
		0, 4, 4, 5, 4, 5, 1, 5, 5, 7,
		2, 5, 7, 6, 3, 5, 6, 4
	};

	private static readonly int[] _box_face = new int[18]
	{
		0, 2, 3, 1, 3, 7, 3, 2, 6, 2,
		0, 4, 0, 1, 5, 7, 6, 4
	};

	private Vector3[] m_LocalVertex;

	private int[] m_HullTriangle;

	private int[] m_Edge;

	private int m_OpenPlane;

	private int[] m_WindowIndex;

	private Vector3[] m_WindowLocalVertex;

	private Transform m_Transform;

	private CachedState m_CachedState;

	private Matrix4x4 m_LastLocalToWorld = Matrix4x4.identity;

	private Vector3[] m_Vertex;

	private Plane[] m_Plane;

	private float[] m_BoundsElement = new float[6];

	private Vector3 m_BoundsCenter;

	private Plane[] m_Frustum;

	private float[] m_FrustumElement;

	private bool m_Updatevolume;

	private Vector3[] m_Frustum2D1;

	private Vector3[] m_Frustum2D2;

	private int m_SurfaceCount;

	private int m_FrustumCount1;

	private ulong m_FrustumMask;

	private int m_FrustumCount;

	private float[] m_WindowVolumeElement1;

	private int m_WindowPlaneCount1;

	private float[] m_WindowVolumeElement2;

	private int m_WindowPlaneCount2;

	private static int[] _clipmask = new int[32];

	private static float[] _d = new float[4];

	private static float[] _p2 = new float[8];

	private static float _threshold = 0.001f;

	private bool HasWindow
	{
		get
		{
			if (m_WindowIndex == null || m_WindowIndex.Length == 0)
			{
				return false;
			}
			return true;
		}
	}

	public void SetVolume(Vector3[] vtx, int[] hulltriangle, int[] edge, Matrix4x4 localToWorldMatrix, bool undergroundbottom = false)
	{
		m_LocalVertex = vtx;
		m_HullTriangle = hulltriangle;
		m_Edge = edge;
		m_Vertex = new Vector3[vtx.Length];
		m_Plane = new Plane[m_HullTriangle.Length / 3];
		m_Frustum = new Plane[m_Plane.Length + m_Edge.Length / 4];
		m_FrustumElement = new float[(m_Plane.Length + m_Edge.Length / 4) * 4];
		m_Frustum2D1 = new Vector3[m_Plane.Length + m_Edge.Length / 4];
		m_Frustum2D2 = new Vector3[m_Plane.Length + m_Edge.Length / 4];
		m_FrustumCount1 = 0;
		m_FrustumMask = 0uL;
		m_FrustumCount = 0;
		m_OpenPlane = -1;
		if (undergroundbottom)
		{
			int num = 0;
			int num2 = 0;
			while (num < m_HullTriangle.Length)
			{
				if (Vector3.Dot(new Plane(m_LocalVertex[m_HullTriangle[num]], m_LocalVertex[m_HullTriangle[num + 2]], m_LocalVertex[m_HullTriangle[num + 1]]).normal, Vector3.up) >= 0.999f)
				{
					m_OpenPlane = num2;
				}
				num += 3;
				num2++;
			}
		}
		UpdateVolume(localToWorldMatrix);
		if (_clipmask.Length < m_Vertex.Length)
		{
			_clipmask = new int[m_Vertex.Length];
		}
	}

	public void SetBoxVolume(Bounds bounds, Matrix4x4 localToWorldMatrix, bool undergroundbottom = false)
	{
		Vector3[] array = new Vector3[8];
		Vector3 min = bounds.min;
		Vector3 max = bounds.max;
		for (int i = 0; i < 8; i++)
		{
			array[i] = new Vector3(((i & 1) != 0) ? max.x : min.x, ((i & 2) != 0) ? max.y : min.y, ((i & 4) != 0) ? max.z : min.z);
		}
		SetVolume(array, _box_face, _box_edge, localToWorldMatrix, undergroundbottom);
	}

	public void SetTowerVolume(Vector2[] point, Vector3 offset, float h, Matrix4x4 localToWorldMatrix, bool makeconvex = false, bool undergroundbottom = false)
	{
		Vector2[] array = (makeconvex ? ConvexHull2d(point) : point);
		Vector3[] array2 = new Vector3[array.Length * 2];
		for (int i = 0; i < array.Length; i++)
		{
			array2[i] = new Vector3(array[i].x, 0f, array[i].y) + offset;
			array2[i + array.Length] = new Vector3(array[i].x, h, array[i].y) + offset;
		}
		List<int> list = new List<int>();
		for (int j = 0; j < array.Length; j++)
		{
			list.AddRange(new int[3]
			{
				j,
				j + array.Length,
				(j + 1) % array.Length
			});
		}
		list.AddRange(new int[3] { 0, 1, 2 });
		list.AddRange(new int[3]
		{
			array.Length,
			array.Length + 2,
			array.Length + 1
		});
		List<int> list2 = new List<int>();
		for (int k = 0; k < array.Length; k++)
		{
			int num = (k + 1) % array.Length;
			list2.AddRange(new int[4]
			{
				k,
				num,
				num,
				num + array.Length
			});
			list2.AddRange(new int[4] { k, array.Length, k, num });
			list2.AddRange(new int[4]
			{
				k,
				array.Length + 1,
				k + array.Length,
				num + array.Length
			});
		}
		SetVolume(array2, list.ToArray(), list2.ToArray(), localToWorldMatrix, undergroundbottom);
	}

	public void SetTowerVolumeWithWindow(Vector2[] point, Vector3 offset, float h, Matrix4x4 localToWorldMatrix, int[] sideidx, Rect[] rect, bool undergroundbottom)
	{
		if (sideidx != null && sideidx.Length != 0)
		{
			List<int> list = new List<int>(sideidx.Length);
			List<Vector3> list2 = new List<Vector3>(rect.Length * 4);
			for (int i = 0; i < sideidx.Length; i++)
			{
				int num = sideidx[i];
				if (num < point.Length)
				{
					Rect rect2 = rect[i];
					int num2 = (num + 1) % point.Length;
					Vector3 vector = new Vector3(point[num].x, 0f, point[num].y);
					Vector3 vector2 = new Vector3(point[num2].x, 0f, point[num2].y) - vector;
					Vector3 vector3 = Vector3.up * h;
					list.Add(num);
					list2.Add(vector + offset + vector2 * rect2.xMin + vector3 * rect2.yMin);
					list2.Add(vector + offset + vector2 * rect2.xMax + vector3 * rect2.yMin);
					list2.Add(vector + offset + vector2 * rect2.xMax + vector3 * rect2.yMax);
					list2.Add(vector + offset + vector2 * rect2.xMin + vector3 * rect2.yMax);
				}
			}
			m_WindowIndex = list.ToArray();
			m_WindowLocalVertex = list2.ToArray();
			m_WindowVolumeElement1 = new float[m_WindowIndex.Length * 4 * 4];
			m_WindowVolumeElement2 = new float[m_WindowIndex.Length * 4 * 4];
		}
		SetTowerVolume(point, offset, h, localToWorldMatrix, makeconvex: false, undergroundbottom);
	}

	public static void GetVolumeEdgeAndHull(int[] polygons, out int[] out_hull, out int[] out_edge)
	{
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		int num = 0;
		int num2 = 0;
		while (num < polygons.Length)
		{
			int num3 = 0;
			for (num3 = 0; polygons[num + num3] != -1; num3++)
			{
			}
			list.Add(polygons[num]);
			list.Add(polygons[num + 2]);
			list.Add(polygons[num + 1]);
			int num4 = num3 - 1;
			int num5 = 0;
			while (num5 < num3)
			{
				int num6 = polygons[num + num4];
				int num7 = polygons[num + num5];
				int i;
				for (i = 0; i < list2.Count; i += 4)
				{
					if (list2.get_Item(i + 2) == num6 && list2.get_Item(i + 3) == num7)
					{
						list2.set_Item(i + 1, num2);
						break;
					}
				}
				if (i == list2.Count)
				{
					list2.AddRange(new int[4] { num2, num2, num7, num6 });
				}
				num4 = num5++;
			}
			num += num3 + 1;
			num2++;
		}
		out_hull = list.ToArray();
		out_edge = list2.ToArray();
	}

	public void SetConvexVolume(Vector3[] points, Matrix4x4 localToWorldMatrix, bool undergroundbottom = false, int limitvertex = 0)
	{
		Vector3[] vtx = EliminateDuplicatedVertices(points);
		ConvexHull3d(vtx, out var out_polygons);
		GetVolumeEdgeAndHull(out_polygons, out var out_hull, out var out_edge);
		SetVolume(vtx, out_hull, out_edge, localToWorldMatrix, undergroundbottom);
	}

	public void SetTransform(Transform transform)
	{
		m_Transform = transform;
		if (transform != null)
		{
			UpdateVolume(transform.localToWorldMatrix);
		}
	}

	public void UpdateVolume(Matrix4x4 localToWorldMatrix)
	{
		for (int i = 0; i < m_LocalVertex.Length; i++)
		{
			m_Vertex[i] = localToWorldMatrix.MultiplyPoint3x4(m_LocalVertex[i]);
		}
		int num = 0;
		int num2 = 0;
		while (num < m_HullTriangle.Length)
		{
			m_Plane[num2] = new Plane(m_Vertex[m_HullTriangle[num]], m_Vertex[m_HullTriangle[num + 2]], m_Vertex[m_HullTriangle[num + 1]]);
			num += 3;
			num2++;
		}
		CalculateBounds(m_BoundsElement, m_Vertex);
		m_BoundsCenter = new Vector3((m_BoundsElement[0] + m_BoundsElement[1]) * 0.5f, (m_BoundsElement[2] + m_BoundsElement[3]) * 0.5f, (m_BoundsElement[4] + m_BoundsElement[5]) * 0.5f);
		m_LastLocalToWorld = localToWorldMatrix;
		m_Updatevolume = true;
	}

	public float[] GetBounds()
	{
		return m_BoundsElement;
	}

	public bool IsStatic()
	{
		if (!(m_Transform == null))
		{
			return false;
		}
		return true;
	}

	public void Enable()
	{
		OcclusionCulling.AddOccluder(this);
	}

	public void Disable()
	{
		OcclusionCulling.RemoveOccluder(this);
	}

	public bool MakeFrustum(Camera camera, Plane[] frustum, bool stereo, Matrix4x4 viewtm1, Matrix4x4 viewtm2, Vector3 campos1, Vector3 campos2, bool cameraChanged = true)
	{
		bool flag = m_Updatevolume;
		if (!flag && m_Transform != null && m_LastLocalToWorld != m_Transform.localToWorldMatrix)
		{
			UpdateVolume(m_Transform.localToWorldMatrix);
			flag = true;
		}
		m_Updatevolume = false;
		if (!cameraChanged && !flag)
		{
			if (m_CachedState != CachedState.None)
			{
				if (m_CachedState != CachedState.Visible)
				{
					return false;
				}
				return true;
			}
			bool flag2 = !(Distance(m_BoundsElement, camera.transform.position) <= camera.nearClipPlane) && ((!stereo) ? MakeFrustumMono(frustum, viewtm1, camera.transform.position, camera.orthographic, camera.transform.forward) : MakeFrustumStereo(frustum, viewtm1, viewtm2, campos1, campos2));
			m_CachedState = (flag2 ? CachedState.Visible : CachedState.Invisible);
			return flag2;
		}
		m_CachedState = CachedState.None;
		Vector3 position = camera.transform.position;
		if (Distance(m_BoundsElement, position) <= camera.nearClipPlane)
		{
			return false;
		}
		if (stereo)
		{
			return MakeFrustumStereo(frustum, viewtm1, viewtm2, campos1, campos2);
		}
		return MakeFrustumMono(frustum, viewtm1, position, camera.orthographic, camera.transform.forward);
	}

	private bool MakeFrustumMono(Plane[] frustum, Matrix4x4 viewtm, Vector3 position, bool cameraortho, Vector3 cameraforward)
	{
		int[] clipmask = _clipmask;
		int num = 255;
		for (int i = 0; i < m_Vertex.Length; i++)
		{
			Vector3 point = m_Vertex[i];
			int num2 = 0;
			for (int j = 0; j < frustum.Length; j++)
			{
				num2 |= ((frustum[j].GetDistanceToPoint(point) < 0f) ? (1 << j) : 0);
			}
			clipmask[i] = num2;
			num &= num2;
		}
		if (num != 0)
		{
			return false;
		}
		ulong[] array = new ulong[(m_Plane.Length + 63) / 64];
		int num3 = 0;
		for (int k = 0; k < m_Plane.Length; k++)
		{
			if (m_Plane[k].GetDistanceToPoint(position) < 0f)
			{
				array[k >> 6] |= (ulong)(1L << k);
				m_Frustum[num3++] = m_Plane[k];
			}
		}
		if (num3 == 0)
		{
			return false;
		}
		if (HasWindow)
		{
			m_WindowPlaneCount1 = 0;
			int num4 = 0;
			int num5 = 0;
			while (num4 < m_WindowIndex.Length)
			{
				int num6 = m_WindowIndex[num4];
				if ((array[num6 >> 6] & (ulong)(1L << num6)) != 0L)
				{
					Vector3 vector = m_LastLocalToWorld.MultiplyPoint3x4(m_WindowLocalVertex[num5]);
					Vector3 vector2 = m_LastLocalToWorld.MultiplyPoint3x4(m_WindowLocalVertex[num5 + 1]);
					Vector3 vector3 = m_LastLocalToWorld.MultiplyPoint3x4(m_WindowLocalVertex[num5 + 2]);
					Vector3 vector4 = m_LastLocalToWorld.MultiplyPoint3x4(m_WindowLocalVertex[num5 + 3]);
					SetPlaneElement(m_WindowVolumeElement1, m_WindowPlaneCount1, vector2, vector, position);
					SetPlaneElement(m_WindowVolumeElement1, m_WindowPlaneCount1 + 4, vector3, vector2, position);
					SetPlaneElement(m_WindowVolumeElement1, m_WindowPlaneCount1 + 8, vector4, vector3, position);
					SetPlaneElement(m_WindowVolumeElement1, m_WindowPlaneCount1 + 12, vector, vector4, position);
					m_WindowPlaneCount1 += 16;
				}
				num4++;
				num5 += 4;
			}
		}
		int num7 = ((m_OpenPlane >= 0) ? m_OpenPlane : (-1));
		m_SurfaceCount = num3;
		Vector2[] array2 = new Vector2[m_Vertex.Length];
		for (int l = 0; l < m_Vertex.Length; l++)
		{
			array2[l] = Proj2D(viewtm, m_Vertex[l]);
		}
		for (int m = 0; m < m_Edge.Length; m += 4)
		{
			int num8 = m_Edge[m];
			int num9 = m_Edge[m + 1];
			if ((((array[num8 >> 6] >> num8) ^ (array[num9 >> 6] >> num9)) & 1) == 0L)
			{
				continue;
			}
			int num10 = m_Edge[m + 2];
			int num11 = m_Edge[m + 3];
			if ((clipmask[num10] & clipmask[num11]) == 0 && m_Edge[m] != num7 && m_Edge[m + 1] != num7)
			{
				Vector3 vector5 = m_Vertex[num10];
				Vector3 vector6 = m_Vertex[num11];
				Plane plane = ((!cameraortho) ? new Plane(vector5, vector6, position) : new Plane(Vector3.Cross(cameraforward, vector6 - vector5), vector5));
				bool flag = plane.GetDistanceToPoint(m_BoundsCenter) < 0f;
				if (flag)
				{
					plane.normal = -plane.normal;
					plane.distance = 0f - plane.distance;
				}
				m_Frustum2D1[num3] = (flag ? MakePlane2D(array2[num11], array2[num10]) : MakePlane2D(array2[num10], array2[num11]));
				m_Frustum[num3++] = plane;
			}
		}
		m_FrustumCount = num3;
		m_FrustumCount1 = num3;
		m_FrustumMask = 0uL;
		SetPlaneElement(m_FrustumElement, m_Frustum, m_FrustumCount);
		return true;
	}

	private bool MakeFrustumStereo(Plane[] frustum, Matrix4x4 viewtm1, Matrix4x4 viewtm2, Vector3 position1, Vector3 position2)
	{
		int[] clipmask = _clipmask;
		int num = 255;
		for (int i = 0; i < m_Vertex.Length; i++)
		{
			Vector3 point = m_Vertex[i];
			int num2 = 0;
			for (int j = 0; j < frustum.Length; j++)
			{
				num2 |= ((frustum[j].GetDistanceToPoint(point) < 0f) ? (1 << j) : 0);
			}
			clipmask[i] = num2;
			num &= num2;
		}
		if (num != 0)
		{
			return false;
		}
		ulong[] array = new ulong[(m_Plane.Length + 63) / 64];
		ulong[] array2 = new ulong[(m_Plane.Length + 63) / 64];
		int num3 = 0;
		for (int k = 0; k < m_Plane.Length; k++)
		{
			if (m_Plane[k].GetDistanceToPoint(position1) < 0f)
			{
				array[k >> 6] |= (ulong)(1L << k);
				if (m_Plane[k].GetDistanceToPoint(position2) < 0f)
				{
					array2[k >> 6] |= (ulong)(1L << k);
					m_Frustum[num3++] = m_Plane[k];
				}
			}
			else if (m_Plane[k].GetDistanceToPoint(position2) < 0f)
			{
				array2[k >> 6] |= (ulong)(1L << k);
			}
		}
		if (num3 == 0)
		{
			return false;
		}
		if (HasWindow)
		{
			m_WindowPlaneCount1 = 0;
			m_WindowPlaneCount2 = 0;
			int num4 = 0;
			int num5 = 0;
			while (num4 < m_WindowIndex.Length)
			{
				int num6 = m_WindowIndex[num4];
				if ((array[num6 >> 6] & (ulong)(1L << num6)) != 0L || (array2[num6 >> 6] & (ulong)(1L << num6)) != 0L)
				{
					Vector3 vector = m_LastLocalToWorld.MultiplyPoint3x4(m_WindowLocalVertex[num5]);
					Vector3 vector2 = m_LastLocalToWorld.MultiplyPoint3x4(m_WindowLocalVertex[num5 + 1]);
					Vector3 vector3 = m_LastLocalToWorld.MultiplyPoint3x4(m_WindowLocalVertex[num5 + 2]);
					Vector3 vector4 = m_LastLocalToWorld.MultiplyPoint3x4(m_WindowLocalVertex[num5 + 3]);
					if ((array[num6 >> 6] & (ulong)(1L << (num6 & 0x3F))) != 0L)
					{
						SetPlaneElement(m_WindowVolumeElement1, m_WindowPlaneCount1, vector2, vector, position1);
						SetPlaneElement(m_WindowVolumeElement1, m_WindowPlaneCount1 + 4, vector3, vector2, position1);
						SetPlaneElement(m_WindowVolumeElement1, m_WindowPlaneCount1 + 8, vector4, vector3, position1);
						SetPlaneElement(m_WindowVolumeElement1, m_WindowPlaneCount1 + 12, vector, vector4, position1);
						m_WindowPlaneCount1 += 16;
					}
					if ((array2[num6 >> 6] & (ulong)(1L << num6)) != 0L)
					{
						SetPlaneElement(m_WindowVolumeElement2, m_WindowPlaneCount2, vector2, vector, position2);
						SetPlaneElement(m_WindowVolumeElement2, m_WindowPlaneCount2 + 4, vector3, vector2, position2);
						SetPlaneElement(m_WindowVolumeElement2, m_WindowPlaneCount2 + 8, vector4, vector3, position2);
						SetPlaneElement(m_WindowVolumeElement2, m_WindowPlaneCount2 + 12, vector, vector4, position2);
						m_WindowPlaneCount2 += 16;
					}
				}
				num4++;
				num5 += 4;
			}
		}
		int num7 = ((m_OpenPlane >= 0) ? m_OpenPlane : (-1));
		m_FrustumMask = 0uL;
		m_SurfaceCount = num3;
		Vector2[] array3 = new Vector2[m_Vertex.Length];
		Vector2[] array4 = new Vector2[m_Vertex.Length];
		for (int l = 0; l < m_Vertex.Length; l++)
		{
			array3[l] = Proj2D(viewtm1, m_Vertex[l]);
		}
		for (int m = 0; m < m_Vertex.Length; m++)
		{
			array4[m] = Proj2D(viewtm2, m_Vertex[m]);
		}
		for (int n = 0; n < m_Edge.Length; n += 4)
		{
			int num8 = m_Edge[n];
			int num9 = m_Edge[n + 1];
			if ((((array[num8 >> 6] >> num8) ^ (array[num9 >> 6] >> num9)) & 1) == 0)
			{
				continue;
			}
			int num10 = m_Edge[n + 2];
			int num11 = m_Edge[n + 3];
			if ((clipmask[num10] & clipmask[num11]) != 0 || m_Edge[n] == num7 || m_Edge[n + 1] == num7)
			{
				continue;
			}
			Vector3 vector5 = m_Vertex[num10];
			Vector3 vector6 = m_Vertex[num11];
			Plane plane = new Plane(vector5, vector6, position1);
			bool flag = plane.GetDistanceToPoint(m_BoundsCenter) < 0f;
			if (flag)
			{
				plane.normal = -plane.normal;
				plane.distance = 0f - plane.distance;
			}
			if ((((array2[num8 >> 6] >> num8) ^ (array2[num9 >> 6] >> num9)) & 1) != 0)
			{
				m_FrustumMask |= (ulong)(1L << num3);
				if (plane.GetDistanceToPoint(position2) < 0f)
				{
					plane = (flag ? new Plane(vector6, vector5, position2) : new Plane(vector5, vector6, position2));
				}
			}
			m_Frustum2D1[num3] = (flag ? MakePlane2D(array3[num11], array3[num10]) : MakePlane2D(array3[num10], array3[num11]));
			m_Frustum2D2[num3] = (flag ? MakePlane2D(array4[num11], array4[num10]) : MakePlane2D(array4[num10], array4[num11]));
			m_Frustum[num3] = plane;
			num3++;
		}
		m_FrustumCount1 = num3;
		for (int num12 = 0; num12 < m_Edge.Length; num12 += 4)
		{
			int num13 = m_Edge[num12];
			int num14 = m_Edge[num12 + 1];
			bool flag2 = (((array[num13 >> 6] >> num13) ^ (array[num14 >> 6] >> num14)) & 1) != 0;
			bool flag3 = (((array2[num13 >> 6] >> num13) ^ (array2[num14 >> 6] >> num14)) & 1) != 0;
			if (!(!flag2 & flag3))
			{
				continue;
			}
			int num15 = m_Edge[num12 + 2];
			int num16 = m_Edge[num12 + 3];
			if ((clipmask[num15] & clipmask[num16]) == 0)
			{
				Vector3 a = m_Vertex[num15];
				Vector3 b = m_Vertex[num16];
				Plane plane2 = new Plane(a, b, position2);
				bool flag4 = plane2.GetDistanceToPoint(m_BoundsCenter) < 0f;
				if (flag4)
				{
					plane2.normal = -plane2.normal;
					plane2.distance = 0f - plane2.distance;
				}
				m_FrustumMask |= (ulong)(1L << num3);
				m_Frustum2D1[num3] = (flag4 ? MakePlane2D(array3[num16], array3[num15]) : MakePlane2D(array3[num15], array3[num16]));
				m_Frustum2D2[num3] = (flag4 ? MakePlane2D(array4[num16], array4[num15]) : MakePlane2D(array4[num15], array4[num16]));
				m_Frustum[num3] = plane2;
				num3++;
			}
		}
		m_FrustumCount = num3;
		SetPlaneElement(m_FrustumElement, m_Frustum, m_FrustumCount);
		return true;
	}

	public bool CullTest(float[] bounds)
	{
		int num = 0;
		int num2 = 0;
		while (num < m_FrustumCount)
		{
			if (bounds[(m_FrustumElement[num2] < 0f) ? 1u : 0u] * m_FrustumElement[num2] + bounds[(m_FrustumElement[num2 + 1] < 0f) ? 3 : 2] * m_FrustumElement[num2 + 1] + bounds[(m_FrustumElement[num2 + 2] < 0f) ? 5 : 4] * m_FrustumElement[num2 + 2] + m_FrustumElement[num2 + 3] <= 0f)
			{
				return false;
			}
			num++;
			num2 += 4;
		}
		if (HasWindow)
		{
			if (WindowOverlapTest(bounds, m_WindowVolumeElement1, m_WindowPlaneCount1))
			{
				return false;
			}
			if (WindowOverlapTest(bounds, m_WindowVolumeElement2, m_WindowPlaneCount2))
			{
				return false;
			}
		}
		return true;
	}

	private static bool WindowOverlapTest(float[] bounds, float[] volumeelenemt, int length)
	{
		for (int i = 0; i < length; i += 16)
		{
			int j;
			for (j = i; j < i + 16 && !(bounds[(volumeelenemt[j] < 0f) ? 1u : 0u] * volumeelenemt[j] + bounds[(volumeelenemt[j + 1] < 0f) ? 3 : 2] * volumeelenemt[j + 1] + bounds[(volumeelenemt[j + 2] < 0f) ? 5 : 4] * volumeelenemt[j + 2] + volumeelenemt[j + 3] > 0f); j += 4)
			{
			}
			if (j == i + 16)
			{
				return true;
			}
		}
		return false;
	}

	public bool ClipRect(ref Rect rect, int planeidx, bool extra)
	{
		return Split(ref rect, (!extra) ? m_Frustum2D1[planeidx] : m_Frustum2D2[planeidx]);
	}

	public int CullTestWithClip(float[] bounds)
	{
		int num = -1;
		int num2 = 0;
		int num3 = 0;
		while (num2 < m_FrustumCount)
		{
			if (bounds[(m_FrustumElement[num3] < 0f) ? 1u : 0u] * m_FrustumElement[num3] + bounds[(m_FrustumElement[num3 + 1] < 0f) ? 3 : 2] * m_FrustumElement[num3 + 1] + bounds[(m_FrustumElement[num3 + 2] < 0f) ? 5 : 4] * m_FrustumElement[num3 + 2] + m_FrustumElement[num3 + 3] <= 0f)
			{
				if (num2 < m_SurfaceCount)
				{
					return -2;
				}
				if (num != -1)
				{
					return -2;
				}
				if (bounds[(m_FrustumElement[num3] > 0f) ? 1u : 0u] * m_FrustumElement[num3] + bounds[(m_FrustumElement[num3 + 1] > 0f) ? 3 : 2] * m_FrustumElement[num3 + 1] + bounds[(m_FrustumElement[num3 + 2] > 0f) ? 5 : 4] * m_FrustumElement[num3 + 2] + m_FrustumElement[num3 + 3] <= 0f)
				{
					return -2;
				}
				num = num2;
			}
			num2++;
			num3 += 4;
		}
		if (HasWindow && WindowOverlapTest(bounds, m_WindowVolumeElement1, m_WindowPlaneCount1))
		{
			return -2;
		}
		return num;
	}

	public int CullTestWithClip(float[] bounds, ref Rect rect1, ref Rect rect2, ref int rectstate)
	{
		int num = -1;
		int num2 = 0;
		int num3 = 0;
		while (num2 < m_SurfaceCount)
		{
			if (bounds[(m_FrustumElement[num3] < 0f) ? 1u : 0u] * m_FrustumElement[num3] + bounds[(m_FrustumElement[num3 + 1] < 0f) ? 3 : 2] * m_FrustumElement[num3 + 1] + bounds[(m_FrustumElement[num3 + 2] < 0f) ? 5 : 4] * m_FrustumElement[num3 + 2] + m_FrustumElement[num3 + 3] <= 0f)
			{
				return -2;
			}
			num2++;
			num3 += 4;
		}
		if (HasWindow && (WindowOverlapTest(bounds, m_WindowVolumeElement1, m_WindowPlaneCount1) || WindowOverlapTest(bounds, m_WindowVolumeElement2, m_WindowPlaneCount2)))
		{
			return -2;
		}
		if ((rectstate & 1) != 0)
		{
			for (int i = m_SurfaceCount; i < m_FrustumCount1; i++)
			{
				Vector3 vector = m_Frustum2D1[i];
				if (vector.x * ((vector.x < 0f) ? rect1.xMax : rect1.xMin) + vector.y * ((vector.y < 0f) ? rect1.yMax : rect1.yMin) + vector.z <= 0f)
				{
					if (num != -1)
					{
						return -2;
					}
					num = i;
				}
			}
		}
		if ((rectstate & 2) != 0)
		{
			for (int j = m_SurfaceCount; j < m_FrustumCount; j++)
			{
				if (j == num || (m_FrustumMask & (ulong)(1L << j)) == 0L)
				{
					continue;
				}
				Vector3 vector2 = m_Frustum2D2[j];
				if (vector2.x * ((vector2.x < 0f) ? rect2.xMax : rect2.xMin) + vector2.y * ((vector2.y < 0f) ? rect2.yMax : rect2.yMin) + vector2.z <= 0f)
				{
					if (num != -1)
					{
						return -2;
					}
					num = j;
				}
			}
		}
		if (num != -1)
		{
			rectstate = (((rectstate & 1) != 0 && Split(ref rect1, m_Frustum2D1[num])) ? 1 : 0) | (((rectstate & 2) != 0 && Split(ref rect2, m_Frustum2D2[num])) ? 2 : 0);
		}
		return num;
	}

	public int CullTestWithClip(float[] bounds, ref Rect rect1)
	{
		int num = -1;
		int num2 = 0;
		int num3 = 0;
		while (num2 < m_FrustumCount)
		{
			if (bounds[(m_FrustumElement[num3] < 0f) ? 1u : 0u] * m_FrustumElement[num3] + bounds[(m_FrustumElement[num3 + 1] < 0f) ? 3 : 2] * m_FrustumElement[num3 + 1] + bounds[(m_FrustumElement[num3 + 2] < 0f) ? 5 : 4] * m_FrustumElement[num3 + 2] + m_FrustumElement[num3 + 3] <= 0f)
			{
				if (num2 < m_SurfaceCount)
				{
					return -2;
				}
				if (num != -1)
				{
					return -2;
				}
				if (bounds[(m_FrustumElement[num3] > 0f) ? 1u : 0u] * m_FrustumElement[num3] + bounds[(m_FrustumElement[num3 + 1] > 0f) ? 3 : 2] * m_FrustumElement[num3 + 1] + bounds[(m_FrustumElement[num3 + 2] > 0f) ? 5 : 4] * m_FrustumElement[num3 + 2] + m_FrustumElement[num3 + 3] <= 0f)
				{
					return -2;
				}
				num = num2;
			}
			num2++;
			num3 += 4;
		}
		if (HasWindow && WindowOverlapTest(bounds, m_WindowVolumeElement1, m_WindowPlaneCount1))
		{
			return -2;
		}
		if (num != -1 && !Split(ref rect1, m_Frustum2D1[num]))
		{
			return -1;
		}
		return num;
	}

	private static void CalculateBounds(float[] boundselement, Vector3[] p)
	{
		boundselement[0] = (boundselement[1] = p[0].x);
		boundselement[2] = (boundselement[3] = p[0].y);
		boundselement[4] = (boundselement[5] = p[0].z);
		for (int i = 1; i < p.Length; i++)
		{
			Vector3 vector = p[i];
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

	private static float Distance(float[] boundselement, Vector3 pos)
	{
		return Mathf.Max(pos.x - boundselement[1], pos.y - boundselement[3], pos.z - boundselement[5], boundselement[0] - pos.x, boundselement[2] - pos.y, boundselement[4] - pos.z);
	}

	private static Vector2 Proj2D(Matrix4x4 m, Vector3 v)
	{
		float num = v.x * m.m30 + v.y * m.m31 + v.z * m.m32 + m.m33;
		return new Vector2((v.x * m.m00 + v.y * m.m01 + v.z * m.m02 + m.m03) / num, (v.x * m.m10 + v.y * m.m11 + v.z * m.m12 + m.m13) / num);
	}

	private static void MakePlaneSet(Vector3[] convex_vtx, int[] convex_polygons, out int[] out_hull_triangles, out int[] out_edge)
	{
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		int num = 0;
		int num2 = 0;
		while (num < convex_polygons.Length)
		{
			int num3 = 0;
			for (num3 = 0; convex_polygons[num + num3] != -1; num3++)
			{
			}
			list.Add(convex_polygons[num]);
			list.Add(convex_polygons[num + 2]);
			list.Add(convex_polygons[num + 1]);
			int num4 = num3 - 1;
			int num5 = 0;
			while (num5 < num3)
			{
				int num6 = convex_polygons[num + num4];
				int num7 = convex_polygons[num + num5];
				int i;
				for (i = 0; i < list2.Count; i += 4)
				{
					if (list2.get_Item(i + 2) == num6 && list2.get_Item(i + 3) == num7)
					{
						list2.set_Item(i + 1, num2);
						break;
					}
				}
				if (i == list2.Count)
				{
					list2.AddRange(new int[4] { num2, num2, num7, num6 });
				}
				num4 = num5++;
			}
			num += num3 + 1;
			num2++;
		}
		out_hull_triangles = list.ToArray();
		out_edge = list2.ToArray();
	}

	private static Vector3 MakePlane2D(Vector2 p1, Vector2 p2)
	{
		Vector2 vector = p2 - p1;
		float num = 0f - vector.y;
		float x = vector.x;
		return new Vector3(num, x, 0f - (num * p1.x + x * p1.y));
	}

	private static bool Split(ref Rect rect, Vector3 plane)
	{
		float[] d = _d;
		float[] p = _p2;
		int num = 0;
		int num2 = 0;
		while (num < 4)
		{
			float num3 = (((num & 1) == 0) ? rect.xMin : rect.xMax);
			float num4 = (((num & 2) == 0) ? rect.yMin : rect.yMax);
			d[num] = plane.x * num3 + plane.y * num4 + plane.z;
			p[num2] = num3;
			p[num2 + 1] = num4;
			if (d[num] <= 0f)
			{
				float num6;
				float num5 = (num6 = num3);
				float num8;
				float num7 = (num8 = num4);
				num++;
				num2 += 2;
				while (num < 4)
				{
					num3 = (((num & 1) == 0) ? rect.xMin : rect.xMax);
					num4 = (((num & 2) == 0) ? rect.yMin : rect.yMax);
					d[num] = plane.x * num3 + plane.y * num4 + plane.z;
					p[num2] = num3;
					p[num2 + 1] = num4;
					if (d[num] <= 0f)
					{
						if (num3 < num5)
						{
							num5 = num3;
						}
						if (num3 > num6)
						{
							num6 = num3;
						}
						if (num4 < num7)
						{
							num7 = num4;
						}
						if (num4 > num8)
						{
							num8 = num4;
						}
					}
					num++;
					num2 += 2;
				}
				int num9 = 0;
				int num10 = 3;
				while (num9 < 4)
				{
					if (d[num10] * d[num9] < 0f)
					{
						float num11 = d[num10] / (d[num10] - d[num9]);
						num3 = p[num10 * 2] + (p[num9 * 2] - p[num10 * 2 + 1]) * num11;
						num4 = p[num10 * 2 + 1] + (p[num9 * 2 + 1] - p[num10 * 2 + 1]) * num11;
						if (num3 < num5)
						{
							num5 = num3;
						}
						if (num3 > num6)
						{
							num6 = num3;
						}
						if (num4 < num7)
						{
							num7 = num4;
						}
						if (num4 > num8)
						{
							num8 = num4;
						}
					}
					num10 = num9++;
				}
				rect.Set(num5, num7, num6 - num5, num8 - num7);
				return true;
			}
			num++;
			num2 += 2;
		}
		return false;
	}

	public static Vector2[] ConvexHull2d(Vector2[] v)
	{
		int num = 0;
		for (int i = 1; i < v.Length; i++)
		{
			if (v[i].y < v[num].y)
			{
				num = i;
			}
		}
		uint[] array = new uint[(v.Length + 31) / 32];
		for (int j = 0; j < array.Length; j++)
		{
			array[j] = 0u;
		}
		List<Vector2> list = new List<Vector2>();
		Vector2 lhs = Vector2.left;
		int num2 = num;
		do
		{
			float num3 = 1f;
			int num4 = -1;
			for (int k = 0; k < v.Length; k++)
			{
				if (k != num2 && (array[k / 32] & (uint)(1 << k % 32)) == 0)
				{
					Vector2 rhs = v[k] - v[num2];
					float num5 = Vector2.Dot(lhs, rhs) / rhs.magnitude;
					if (num5 < num3)
					{
						num3 = num5;
						num4 = k;
					}
				}
			}
			if (num3 == -1f && list.Count > 0)
			{
				list.set_Item(list.Count - 1, v[num4]);
			}
			else
			{
				list.Add(v[num4]);
			}
			array[num4 / 32] |= (uint)(1 << num4 % 32);
			lhs = Vector3.Normalize(v[num2] - v[num4]);
			num2 = num4;
		}
		while (num2 != num);
		return list.ToArray();
	}

	public static void ConvexHull3d(Vector3[] vtx, out int[] out_polygons)
	{
		int num = 0;
		float x = vtx[num].x;
		for (int i = 1; i < vtx.Length; i++)
		{
			if (vtx[i].x < x || (vtx[i].x == x && vtx[i].z > vtx[num].z))
			{
				num = i;
				x = vtx[num].x;
			}
		}
		int num2 = -1;
		float num3 = -1f;
		Vector3 vector = vtx[num];
		for (int j = 0; j < vtx.Length; j++)
		{
			if (j == num)
			{
				continue;
			}
			Vector3 vector2 = vtx[j] - vector;
			float num4 = Mathf.Sqrt(Vector2.SqrMagnitude(vector2));
			if (num4 != 0f)
			{
				float num5 = vector2.y / num4;
				if (num2 == -1 || num5 > num3 || (num5 == num3 && vtx[j].z > vtx[num2].z))
				{
					num2 = j;
					num3 = num5;
				}
			}
		}
		int[] array = GatherPolygon(vtx, num, num2, Vector3.back);
		out_polygons = array;
	}

	public static Vector3[] Quantization(Vector3[] vtx, int resolution)
	{
		Bounds bounds = new Bounds(vtx[0], Vector3.zero);
		for (int i = 1; i < vtx.Length; i++)
		{
			bounds.Encapsulate(vtx[i]);
		}
		Vector3 min = bounds.min;
		float num = Mathf.Max(bounds.size.x, bounds.size.y, bounds.size.z) * (1f / (float)resolution);
		List<Vector3> list = new List<Vector3>();
		HashSet<int> hashSet = new HashSet<int>();
		int num2 = resolution + 1;
		int num3 = num2 * (resolution + 1);
		for (int j = 0; j < vtx.Length; j++)
		{
			int num4 = (int)((vtx[j].x - min.x) / num);
			int num5 = (int)((vtx[j].y - min.y) / num);
			int num6 = (int)((vtx[j].z - min.z) / num);
			if (hashSet.Add(num4 + num5 * num2 + num6 * num3))
			{
				list.Add(min + new Vector3(((float)num4 + 0.5f) * num, ((float)num5 + 0.5f) * num, ((float)num6 + 0.5f) * num));
			}
		}
		return list.ToArray();
	}

	public static Vector3[] ReduceVertexForConvex(Vector3[] vtx, int[] polygons, int tragetcount)
	{
		List<Vector3> list = new List<Vector3>(vtx);
		while (list.Count > tragetcount)
		{
			list.Sort((Vector3 A, Vector3 B) => A.x.CompareTo(B.x));
			int index = 0;
			int index2 = 1;
			float num = Vector3.Distance(list.get_Item(index), list.get_Item(index2));
			for (int num2 = 0; num2 < list.Count; num2++)
			{
				float x = list.get_Item(num2).x;
				for (int num3 = num2 + 1; num3 < list.Count; num3++)
				{
					if (!(list.get_Item(num2).x - x <= num))
					{
						break;
					}
					float num4 = Vector3.Distance(list.get_Item(num2), list.get_Item(num3));
					if (num4 < num)
					{
						index = num2;
						index2 = num3;
						num = num4;
					}
				}
			}
			list.set_Item(index, (list.get_Item(index) + list.get_Item(index2)) * 0.5f);
			list.RemoveAt(index2);
		}
		return list.ToArray();
	}

	public static Vector3[] EliminateDuplicatedVertices(Vector3[] v)
	{
		List<Vector3> list = new List<Vector3>(v.Length);
		HashSet<float> hashSet = new HashSet<float>();
		for (int i = 0; i < v.Length; i++)
		{
			if (hashSet.Add(v[i].x))
			{
				list.Add(v[i]);
				continue;
			}
			int num = 0;
			for (num = 0; num < list.Count && !(list.get_Item(num) == v[i]); num++)
			{
			}
			if (num == list.Count)
			{
				list.Add(v[i]);
			}
		}
		return list.ToArray();
	}

	private static int[] GatherPolygon(Vector3[] vtx, int p1, int p2, Vector3 sidedirection0)
	{
		List<int> list = new List<int>();
		Stack<Queue> val = new Stack<Queue>();
		Queue<Queue> val2 = new Queue<Queue>();
		val2.Enqueue(new Queue
		{
			v1 = p1,
			v2 = p2,
			sidedirection = sidedirection0
		});
		HashSet<int> hashSet = new HashSet<int>();
		HashSet<int> hashSet2 = new HashSet<int>();
		while (val2.Count > 0)
		{
			Queue queue = val2.Dequeue();
			val.Push(queue);
			if (hashSet.Contains(queue.v1 + (queue.v2 << 16)))
			{
				continue;
			}
			int[] array = FindTopPolygon(vtx, queue.v1, queue.v2, queue.sidedirection);
			if (array.Length < 3)
			{
				continue;
			}
			int num = 0;
			int num2 = array.Length - 1;
			while (num < array.Length)
			{
				hashSet.Add(array[num2] + (array[num] << 16));
				num2 = num++;
			}
			for (int num3 = array.Length - 1; num3 >= 0; num3--)
			{
				list.Add(array[num3]);
			}
			list.Add(-1);
			Vector3 lhs = Vector3.Cross(vtx[array[2]] - vtx[array[0]], vtx[array[1]] - vtx[array[0]]);
			int num4 = 0;
			int num5 = array.Length - 1;
			while (num4 < array.Length)
			{
				if (hashSet2.Add(array[num4] + (array[num5] << 16)))
				{
					queue = ((val.Count > 0) ? val.Pop() : new Queue());
					queue.v1 = array[num4];
					queue.v2 = array[num5];
					queue.sidedirection = Vector3.Normalize(Vector3.Cross(lhs, vtx[queue.v1] - vtx[queue.v2]));
					val2.Enqueue(queue);
				}
				num5 = num4++;
			}
		}
		return list.ToArray();
	}

	private static int[] FindTopPolygon(Vector3[] vtx, int p1, int p2, Vector3 sidedirection)
	{
		float num = -1f;
		int num2 = -1;
		Vector3 vector = vtx[p1];
		Vector3 vector2 = Vector3.Normalize(vtx[p2] - vector);
		for (int i = 0; i < vtx.Length; i++)
		{
			if (i != p1 && i != p2)
			{
				Vector3 vector3 = vtx[i] - vector;
				float num3 = Vector3.Dot(sidedirection, Vector3.Normalize(vector3 - vector2 * Vector3.Dot(vector2, vector3)));
				if (num3 > num)
				{
					num2 = i;
					num = num3;
				}
			}
		}
		List<int> list = new List<int>();
		list.Add(p1);
		list.Add(p2);
		list.Add(num2);
		Vector3 vector4 = Vector3.Normalize(Vector3.Cross(vector2, vtx[num2] - vector));
		for (int j = 0; j < vtx.Length; j++)
		{
			if (j != p1 && j != p2 && j != num2 && Vector3.Dot(Vector3.Normalize(vtx[j] - vector), vector4) > 0f - _threshold)
			{
				list.Add(j);
			}
		}
		return MakeConvex(vtx, list.ToArray(), vector2, vector4);
	}

	private static int[] MakeConvex(Vector3[] vtx, int[] p, Vector3 axis, Vector3 up)
	{
		int num = FindMinPoint(vtx, p, axis);
		Vector3 dir = Vector3.Normalize(Vector3.Cross(axis, up));
		List<int> list = new List<int>();
		for (int i = 0; i < p.Length; i++)
		{
			int num2 = FindNextPoint(vtx, p, num, dir);
			if (list.IndexOf(num2) != -1)
			{
				break;
			}
			list.Add(num2);
			dir = Vector3.Normalize(vtx[num2] - vtx[num]);
			num = num2;
		}
		Vector3.Dot(Vector3.Cross(vtx[list.get_Item(1)] - vtx[list.get_Item(0)], vtx[list.get_Item(2)] - vtx[list.get_Item(0)]), up);
		_ = 0f;
		return list.ToArray();
	}

	private static int FindMinPoint(Vector3[] vtx, int[] p, Vector3 axis)
	{
		int num = -1;
		float num2 = -1f;
		for (int i = 0; i < p.Length; i++)
		{
			float num3 = Vector3.Dot(axis, vtx[p[i]]);
			if (num == -1 || num3 < num2)
			{
				num = p[i];
				num2 = num3;
			}
		}
		return num;
	}

	private static int FindNextPoint(Vector3[] vtx, int[] p, int p0, Vector3 dir)
	{
		int num = -1;
		float num2 = -1f;
		Vector3 vector = vtx[p0];
		for (int i = 0; i < p.Length; i++)
		{
			if (p[i] != p0)
			{
				Vector3 vector2 = vtx[p[i]] - vector;
				float num3 = Vector3.Dot(Vector3.Normalize(vector2), dir);
				if ((num == -1 || num3 > num2 - _threshold) && (num == -1 || !(num3 < num2 + 0.0001f) || !(Vector3.Magnitude(vector2) < Vector3.Magnitude(vtx[num] - vector))))
				{
					num = p[i];
					num2 = num3;
				}
			}
		}
		return num;
	}

	public static void SetPlaneElement(float[] planeelement, Plane[] plane, int count)
	{
		int num = 0;
		int num2 = 0;
		while (num < count)
		{
			Vector3 normal = plane[num].normal;
			planeelement[num2] = normal.x;
			planeelement[num2 + 1] = normal.y;
			planeelement[num2 + 2] = normal.z;
			planeelement[num2 + 3] = plane[num].distance;
			num++;
			num2 += 4;
		}
	}

	public static void SetPlaneElement(float[] planeelement, int offset, Vector3 p0, Vector3 p1, Vector3 p2)
	{
		Vector3 lhs = Vector3.Normalize(Vector3.Cross(p1 - p0, p2 - p0));
		planeelement[offset] = lhs.x;
		planeelement[offset + 1] = lhs.y;
		planeelement[offset + 2] = lhs.z;
		planeelement[offset + 3] = 0f - Vector3.Dot(lhs, p0);
	}

	public static float[] GetPlaneElement(Plane[] plane)
	{
		float[] array = new float[plane.Length * 4];
		SetPlaneElement(array, plane, plane.Length);
		return array;
	}
}
