using System;
using System.Collections.Generic;
using UnityEngine;

public class OceanMeshData
{
	private DateTime m_startTime;

	private Vector3[,] m_displacementMatrix = new Vector3[65, 65];

	private Vector2[,] m_sourceRT = new Vector2[65, 65];

	private List<Vector3> m_surfaceVertices = new List<Vector3>();

	private List<Vector3> m_surfaceVerticesSrcPos = new List<Vector3>();

	private List<Vector3> m_surfaceNormals = new List<Vector3>();

	private List<Vector4> m_surfaceTangent = new List<Vector4>();

	private List<Color> m_surfaceColors = new List<Color>();

	private Vector3[] m_borderVertices;

	private Vector3[] m_borderVerticesSrcPos;

	private Mesh m_surfaceMesh;

	private Mesh m_borderMesh;

	public float m_radius;

	public float m_borderHeight;

	private const int DiaPointCount = 64;

	public RTRecordFrame m_waveFrame;

	public void Init(float _1, float _1)
	{
		m_startTime = DateTime.Now;
		m_radius = _1;
		m_borderHeight = _1;
		m_surfaceMesh = new Mesh();
		m_borderMesh = new Mesh();
		m_surfaceVertices.Clear();
		List<Vector2> list = new List<Vector2>();
		List<int> list2 = new List<int>();
		List<float> list3 = new List<float>();
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		float num4 = _1 * _1;
		int num5 = 32;
		list3.Add(0f);
		list3.Add((float)Math.PI / 2f);
		list3.Add((float)Math.PI);
		list3.Add(4.712389f);
		list3.Add((float)Math.PI * 2f);
		for (int i = 0; i <= 64; i++)
		{
			int num6 = 0;
			int num7 = 0;
			bool flag = i == 0 || i == num5 || i == 64;
			float num8 = ((float)i / 64f * 2f - 1f) * _1;
			float num9 = SafeSqrt(num4 - num8 * num8);
			int num10 = -Mathf.FloorToInt(num9 / _1 * (float)num5);
			switch (i)
			{
			case 0:
			case 64:
				num10 = 0;
				break;
			case 32:
				num10 = -32;
				break;
			}
			if (i < num5)
			{
				float num11 = (((float)i + 1f) / 64f * 2f - 1f) * _1;
				for (int j = -Mathf.FloorToInt(SafeSqrt(num4 - num11 * num11) / _1 * (float)num5); j < num10; j++)
				{
					float num12 = _1 * (float)j / (float)num5;
					float num13 = 0f - SafeSqrt(num4 - num12 * num12);
					m_surfaceVertices.Add(new Vector3(num12, 0f, num13));
					list.Add(new Vector2(num12 / _1, num13 / _1));
					num6++;
					num7++;
					float num14 = Mathf.Acos((0f - num13) / _1);
					list3.Add(num14);
					list3.Add((float)Math.PI - num14);
					list3.Add((float)Math.PI + num14);
					list3.Add((float)Math.PI * 2f - num14);
				}
			}
			else if (i > num5)
			{
				float num15 = (((float)i - 1f) / 64f * 2f - 1f) * _1;
				for (int k = -Mathf.FloorToInt(SafeSqrt(num4 - num15 * num15) / _1 * (float)num5); k < num10; k++)
				{
					float num16 = _1 * (float)k / (float)num5;
					float num17 = SafeSqrt(num4 - num16 * num16);
					m_surfaceVertices.Add(new Vector3(num16, 0f, num17));
					list.Add(new Vector2(num16 / _1, num17 / _1));
					num6++;
					num7++;
				}
			}
			if (!flag)
			{
				m_surfaceVertices.Add(new Vector3(0f - num9, 0f, num8));
				list.Add(new Vector2((0f - num9) / _1, num8 / _1));
				num6++;
				float num18 = Mathf.Acos((0f - num8) / _1);
				list3.Add(num18);
				list3.Add((float)Math.PI * 2f - num18);
			}
			for (int l = num10; l <= -num10; l++)
			{
				float num19 = _1 * (float)l / (float)num5;
				m_surfaceVertices.Add(new Vector3(num19, 0f, num8));
				list.Add(new Vector2(num19 / _1, num8 / _1));
				num6++;
			}
			if (!flag)
			{
				m_surfaceVertices.Add(new Vector3(num9, 0f, num8));
				list.Add(new Vector2(num9 / _1, num8 / _1));
				num6++;
			}
			if (i < num5)
			{
				float num20 = (((float)i + 1f) / 64f * 2f - 1f) * _1;
				int num21 = Mathf.FloorToInt(SafeSqrt(num4 - num20 * num20) / _1 * (float)num5);
				for (int m = -num10 + 1; m <= num21; m++)
				{
					float num22 = _1 * (float)m / (float)num5;
					float num23 = 0f - SafeSqrt(num4 - num22 * num22);
					m_surfaceVertices.Add(new Vector3(num22, 0f, num23));
					list.Add(new Vector2(num22 / _1, num23 / _1));
					num6++;
				}
			}
			else if (i > num5)
			{
				float num24 = (((float)i - 1f) / 64f * 2f - 1f) * _1;
				int num25 = Mathf.FloorToInt(SafeSqrt(num4 - num24 * num24) / _1 * (float)num5);
				for (int n = -num10 + 1; n <= num25; n++)
				{
					float num26 = _1 * (float)n / (float)num5;
					float num27 = SafeSqrt(num4 - num26 * num26);
					m_surfaceVertices.Add(new Vector3(num26, 0f, num27));
					list.Add(new Vector2(num26 / _1, num27 / _1));
					num6++;
				}
			}
			if (i > 0)
			{
				if (i <= num5)
				{
					int num28 = 0;
					for (int num29 = num7; num29 < num6 - num7 - 1; num29++)
					{
						list2.Add(num + num29);
						list2.Add(num + num29 + 1);
						list2.Add(num2 + num28);
						for (; m_surfaceVertices.get_Item(num + num29 + 1).x - m_surfaceVertices.get_Item(num2 + num28).x > float.Epsilon && num28 < num3 - 1; num28++)
						{
							list2.Add(num2 + num28);
							list2.Add(num + num29 + 1);
							list2.Add(num2 + num28 + 1);
						}
					}
				}
				else
				{
					int num30 = 0;
					for (int num31 = 0; num31 < num3 - 1; num31++)
					{
						list2.Add(num2 + num31);
						list2.Add(num + num30);
						list2.Add(num2 + num31 + 1);
						for (; m_surfaceVertices.get_Item(num2 + num31 + 1).x - m_surfaceVertices.get_Item(num + num30).x > float.Epsilon && num30 < num6 - 1; num30++)
						{
							list2.Add(num + num30);
							list2.Add(num + num30 + 1);
							list2.Add(num2 + num31 + 1);
						}
					}
				}
			}
			num2 = num;
			num3 = num6;
			num += num6;
		}
		m_surfaceNormals.Clear();
		m_surfaceTangent.Clear();
		m_surfaceColors.Clear();
		for (int num32 = 0; num32 < m_surfaceVertices.Count; num32++)
		{
			m_surfaceNormals.Add(Vector3.up);
			m_surfaceTangent.Add(new Vector4(0f, 0f, 1f, 1f));
			m_surfaceColors.Add(Color.black);
		}
		m_surfaceMesh.vertices = m_surfaceVertices.ToArray();
		m_surfaceMesh.triangles = list2.ToArray();
		m_surfaceMesh.normals = m_surfaceNormals.ToArray();
		m_surfaceMesh.uv = list.ToArray();
		m_surfaceVerticesSrcPos.Clear();
		m_surfaceVerticesSrcPos.AddRange(m_surfaceVertices);
		list3.Sort();
		m_borderVertices = new Vector3[list3.Count * 2];
		Vector3[] array = new Vector3[list3.Count * 2];
		Vector4[] array2 = new Vector4[list3.Count * 2];
		Vector2[] array3 = new Vector2[list3.Count * 2];
		int[] array4 = new int[list3.Count * 6 - 6];
		for (int num33 = 0; num33 < list3.Count; num33++)
		{
			m_borderVertices[num33 * 2] = new Vector3(Mathf.Sin(list3.get_Item(num33)), 0f, Mathf.Cos(list3.get_Item(num33))) * _1;
			m_borderVertices[num33 * 2 + 1] = m_borderVertices[num33 * 2] + Vector3.up * (0f - _1);
			array[num33 * 2] = new Vector3(Mathf.Sin(list3.get_Item(num33)), 0f, Mathf.Cos(list3.get_Item(num33)));
			array[num33 * 2 + 1] = array[num33 * 2];
			array2[num33 * 2] = new Vector4(0f, 1f, 0f, 1f);
			array2[num33 * 2 + 1] = new Vector4(0f, 1f, 0f, 1f);
			_ = list3.get_Item(num33) / (float)Math.PI;
			float x = list3.get_Item(num33) / (float)Math.PI * 0.5f;
			array3[num33 * 2] = new Vector2(x, 0f);
			array3[num33 * 2 + 1] = new Vector2(x, 1f);
		}
		int count = list3.Count;
		for (int num34 = 0; num34 < count - 1; num34++)
		{
			array4[num34 * 6] = num34 * 2;
			array4[num34 * 6 + 1] = num34 * 2 + 1;
			array4[num34 * 6 + 2] = num34 * 2 + 2;
			array4[num34 * 6 + 3] = num34 * 2 + 2;
			array4[num34 * 6 + 4] = num34 * 2 + 1;
			array4[num34 * 6 + 5] = num34 * 2 + 3;
		}
		m_borderVerticesSrcPos = new Vector3[m_borderVertices.Length];
		Array.Copy(m_borderVertices, m_borderVerticesSrcPos, m_borderVertices.Length);
		m_borderMesh.vertices = m_borderVertices;
		m_borderMesh.normals = array;
		m_borderMesh.SetTangents(array2);
		m_borderMesh.triangles = array4;
		m_borderMesh.uv = array3;
	}

	private float SafeSqrt(float _1)
	{
		return Mathf.Sqrt(Mathf.Max(0f, _1));
	}

	public Mesh GetSurfaceMesh()
	{
		return m_surfaceMesh;
	}

	public Mesh GetBorderMesh()
	{
		return m_borderMesh;
	}

	public void UpdateMesh(float _1)
	{
		for (int i = 0; i < m_displacementMatrix.Length; i++)
		{
			int num = i / 65;
			int num2 = i % 65;
			int num3 = num % RTRecordFrame.PointCount;
			int num4 = num2 % RTRecordFrame.PointCount;
			m_displacementMatrix[num, num2] = m_waveFrame.m_displacementMatrix[num3 * RTRecordFrame.PointCount + num4] * _1;
			m_sourceRT[num, num2] = m_waveFrame.m_foamMatrix[num3 * RTRecordFrame.PointCount + num4];
		}
		UpdateVertData();
	}

	private void UpdateVertData()
	{
		for (int i = 0; i < m_surfaceVertices.Count; i++)
		{
			m_surfaceVertices.set_Item(i, UpdatedPointGet(m_surfaceVerticesSrcPos.get_Item(i), out var , out var _2, out var _3));
			m_surfaceNormals.set_Item(i, );
			m_surfaceTangent.set_Item(i, _2);
			m_surfaceColors.set_Item(i, _3);
		}
		for (int j = 0; j < m_borderVertices.Length; j++)
		{
			if ((j & 1) == 0)
			{
				m_borderVertices[j] = UpdatedPointGet(m_borderVerticesSrcPos[j]);
			}
		}
		m_surfaceMesh.SetVertices(m_surfaceVertices);
		m_surfaceMesh.SetNormals(m_surfaceNormals);
		m_surfaceMesh.SetTangents(m_surfaceTangent);
		m_surfaceMesh.SetColors(m_surfaceColors);
		m_borderMesh.SetVertices(m_borderVertices);
	}

	public Vector3 UpdatedPointGet(Vector3 _1, out Vector3 _1, out Vector4 _1, out Color _1)
	{
		float num = (_1.x / m_radius * 0.5f + 0.5f) * 64f;
		float num2 = (_1.z / m_radius * 0.5f + 0.5f) * 64f;
		Vector3 vector = DisplacementGet(num, num2);
		float num3 = _1.sqrMagnitude / m_radius / m_radius;
		if (num3 > 0.9f)
		{
			float num4 = (1f - num3) * 10f;
			vector.x *= num4;
			vector.z *= num4;
		}
		int num5 = Mathf.FloorToInt(num);
		int num6 = num5 + 1;
		if (num5 == 64)
		{
			num5--;
			num6--;
		}
		int num7 = Mathf.FloorToInt(num2);
		int num8 = num7 + 1;
		if (num7 == 64)
		{
			num7--;
			num8--;
		}
		Vector3 vector2 = m_displacementMatrix[num5, num7];
		Vector3 vector3 = m_displacementMatrix[num6, num7] + Vector3.right * m_radius * 2f / 64f;
		Vector3 vector4 = m_displacementMatrix[num5, num8] + Vector3.forward * m_radius * 2f / 64f;
		_1 = Vector3.Cross(vector4 - vector2, vector3 - vector2).normalized;
		Vector3 normalized = Vector3.Cross(Vector3.Cross(_1, Vector3.up), _1).normalized;
		_1 = new Vector4(normalized.x, normalized.y, normalized.z, 1f);
		Vector2 vector5 = m_sourceRT[Mathf.RoundToInt(num), Mathf.RoundToInt(num2)];
		_1 = new Color(vector5.x, vector5.y, vector.y);
		return _1 + vector;
	}

	private Vector3 UpdatedPointGet(Vector3 _1)
	{
		float num = (_1.x / m_radius * 0.5f + 0.5f) * 64f;
		float num2 = (_1.z / m_radius * 0.5f + 0.5f) * 64f;
		Vector3 vector = DisplacementGet(num, num2);
		float num3 = _1.sqrMagnitude / m_radius / m_radius;
		if (num3 > 0.9f)
		{
			float num4 = (1f - num3) * 10f;
			vector.x *= num4;
			vector.z *= num4;
		}
		return _1 + vector;
	}

	private Vector3 DisplacementGet(float _1, float _1)
	{
		int num = Mathf.FloorToInt(_1);
		float t = _1 - (float)num;
		int num2 = Mathf.FloorToInt(_1);
		float t2 = _1 - (float)num2;
		int num3 = Math.Min(64, num + 1);
		int num4 = Math.Min(64, num2 + 1);
		return Vector3.Lerp(Vector3.Lerp(m_displacementMatrix[num, num2], m_displacementMatrix[num3, num2], t), Vector3.Lerp(m_displacementMatrix[num, num4], m_displacementMatrix[num3, num4], t), t2);
	}
}
