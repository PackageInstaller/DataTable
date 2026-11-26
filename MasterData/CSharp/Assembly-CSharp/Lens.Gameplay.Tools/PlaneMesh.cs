using Azur.Gameplay.Core.Asset;
using UnityEngine;

namespace Lens.Gameplay.Tools;

[RequireComponent(typeof(MeshRenderer))]
[RequireComponent(typeof(MeshFilter))]
public class PlaneMesh : MonoBehaviour
{
	[SerializeField]
	private bool m_realtime;

	[SerializeField]
	private MeshFilter m_targetMesh;

	[SerializeField]
	private float m_terrainMaxHeight = 40f;

	[SerializeField]
	private float m_terrainHeightOffset;

	[SerializeField]
	private float m_width = 100f;

	[SerializeField]
	private float m_height = 100f;

	[SerializeField]
	private Vector2 m_segmentConf = new Vector2(50f, 50f);

	private Vector3[] m_vertives;

	private Vector2[] m_uvs;

	private int[] m_triangles;

	private Vector2 m_size;

	private Vector2 m_segment;

	private Transform m_tempTransform;

	private void Start()
	{
	}

	private void OnDestroy()
	{
	}

	public void ResetTerrain()
	{
		SetTerrain(m_width, m_height, (uint)m_segmentConf.x, (uint)m_segmentConf.y);
	}

	public void BakeTerrain()
	{
		if (m_targetMesh == null)
		{
			Debug.LogError("you must set target terrain mesh");
		}
		MeshCollider meshCollider = m_targetMesh.GetComponent<MeshCollider>();
		if (meshCollider == null)
		{
			meshCollider = m_targetMesh.gameObject.AddComponent<MeshCollider>();
			meshCollider.sharedMesh = m_targetMesh.sharedMesh;
		}
		SetTerrain(m_width, m_height, (uint)m_segmentConf.x, (uint)m_segmentConf.y);
		Object.DestroyImmediate(meshCollider);
	}

	public void SetTerrain(float width, float height, uint segmentX, uint segmentY)
	{
		m_tempTransform = new GameObject("temp").transform;
		m_tempTransform.position = Vector3.zero;
		m_tempTransform.rotation = Quaternion.identity;
		m_tempTransform.gameObject.hideFlags = HideFlags.HideInHierarchy;
		m_size = new Vector2(width, height);
		m_segment = new Vector2(segmentX, segmentY);
		GetVertives();
		DrawMesh();
		Object.DestroyImmediate(m_tempTransform.gameObject);
	}

	private void DrawMesh()
	{
		MeshFilter component = GetComponent<MeshFilter>();
		Mesh mesh = component.sharedMesh;
		if (mesh == null)
		{
			mesh = AssetManager.Instance.NewMesh("PlaneMesh");
		}
		GetComponent<MeshRenderer>().sharedMaterial = new Material(Shader.Find("Lens Render Pipeline/Standard/Lit"));
		mesh.Clear();
		mesh.vertices = m_vertives;
		mesh.uv = m_uvs;
		mesh.triangles = m_triangles;
		mesh.RecalculateNormals();
		mesh.RecalculateBounds();
		component.sharedMesh = mesh;
	}

	private Vector3[] GetVertives()
	{
		int num = Mathf.FloorToInt((m_segment.x + 1f) * (m_segment.y + 1f));
		float num2 = m_size.x / m_segment.x;
		float num3 = m_size.y / m_segment.y;
		int num4 = 0;
		GetUV();
		GetTriangles();
		m_vertives = new Vector3[num];
		for (int i = 0; (float)i < m_segment.y + 1f; i++)
		{
			for (int j = 0; (float)j < m_segment.x + 1f; j++)
			{
				float height = GetHeight((float)j * num2, (float)i * num3);
				m_vertives[num4] = new Vector3((float)j * num2, height, (float)i * num3);
				num4++;
			}
		}
		return m_vertives;
	}

	private Vector2[] GetUV()
	{
		int num = Mathf.FloorToInt((m_segment.x + 1f) * (m_segment.y + 1f));
		m_uvs = new Vector2[num];
		float num2 = 1f / m_segment.x;
		float num3 = 1f / m_segment.y;
		uint num4 = 0u;
		for (int i = 0; (float)i < m_segment.y + 1f; i++)
		{
			for (int j = 0; (float)j < m_segment.x + 1f; j++)
			{
				m_uvs[num4] = new Vector2((float)j * num2, (float)i * num3);
				num4++;
			}
		}
		return m_uvs;
	}

	private int[] GetTriangles()
	{
		int num = Mathf.FloorToInt(m_segment.x * m_segment.y * 6f);
		m_triangles = new int[num];
		uint num2 = 0u;
		for (int i = 0; (float)i < m_segment.y; i++)
		{
			for (int j = 0; (float)j < m_segment.x; j++)
			{
				int num3 = Mathf.FloorToInt(m_segment.x) + 1;
				int num4 = j + i * num3;
				int num5 = j + (i + 1) * num3;
				m_triangles[num2] = num4;
				m_triangles[num2 + 1] = num5 + 1;
				m_triangles[num2 + 2] = num4 + 1;
				m_triangles[num2 + 3] = num4;
				m_triangles[num2 + 4] = num5;
				m_triangles[num2 + 5] = num5 + 1;
				num2 += 6;
			}
		}
		return m_triangles;
	}

	private float GetHeight(float x, float z)
	{
		if (Physics.Raycast(m_tempTransform.TransformPoint(new Vector3(transform.position.x + x, m_terrainMaxHeight, transform.position.z + z)), Vector3.down, out var hitInfo))
		{
			return hitInfo.point.y + m_terrainHeightOffset;
		}
		return transform.position.y;
	}
}
