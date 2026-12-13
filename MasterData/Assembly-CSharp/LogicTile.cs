using System;
using BlackJack.ConfigData;
using UnityEngine;

public class LogicTile : MonoBehaviour
{
	public int m_xIndex;

	public int m_yIndex;

	public BattleMapFloor m_battleMapHeight;

	public SlopeType m_slopeType;

	public GridType m_grid;

	public string m_attackBufListStr = "";

	public string m_defendBufListStr = "";

	private readonly int[] m_triangles = new int[24]
	{
		0, 8, 9, 0, 9, 1, 2, 10, 11, 2,
		11, 3, 4, 12, 13, 4, 13, 5, 6, 14,
		15, 6, 15, 7
	};

	private readonly Vector3[] m_offsetDir = new Vector3[8]
	{
		new Vector3(-1f, 0f, -1f),
		new Vector3(1f, 0f, -1f),
		new Vector3(1f, 0f, -1f),
		new Vector3(1f, 0f, 1f),
		new Vector3(1f, 0f, 1f),
		new Vector3(-1f, 0f, 1f),
		new Vector3(-1f, 0f, 1f),
		new Vector3(-1f, 0f, -1f)
	};

	private readonly Vector3[] m_vertices = new Vector3[16];

	private readonly Vector2[] m_uvs = new Vector2[16]
	{
		new Vector2(0f, 0f),
		new Vector2(0f, 1f),
		new Vector2(0f, 1f),
		new Vector2(0f, 2f),
		new Vector2(0f, 2f),
		new Vector2(0f, 3f),
		new Vector2(0f, 3f),
		new Vector2(0f, 4f),
		new Vector2(1f, 0f),
		new Vector2(1f, 1f),
		new Vector2(1f, 1f),
		new Vector2(1f, 2f),
		new Vector2(1f, 2f),
		new Vector2(1f, 3f),
		new Vector2(1f, 3f),
		new Vector2(1f, 4f)
	};

	private Material m_tileAroundMat;

	public GameObject TileBaseInstance { get; set; }

	public Material TileMaterial
	{
		get
		{
			Material sharedMaterial = TileBaseInstance.GetComponent<MeshRenderer>().sharedMaterial;
			TileBaseInstance.GetComponent<MeshRenderer>().sharedMaterial = new Material(sharedMaterial);
			return TileBaseInstance.GetComponent<MeshRenderer>().sharedMaterial;
		}
	}

	public GameObject AroundObject { get; set; }

	private Material TileAroundMat => m_tileAroundMat;

	public string Position()
	{
		return $"({m_xIndex}, {m_yIndex})";
	}

	public bool Equal(LogicTile _1)
	{
		if (m_yIndex == _1.m_yIndex)
		{
			return m_xIndex == _1.m_xIndex;
		}
		return false;
	}

	public void DrawTileAroundMesh(Transform _1)
	{
		CaculateMeshVertices();
		CaculateEdgeWeights();
		CaculateSlopeOffset();
		ReCaculateUv();
		if (AroundObject != null)
		{
			UnityEngine.Object.DestroyImmediate(AroundObject);
			AroundObject = null;
		}
		AroundObject = new GameObject($"Around_{m_xIndex}_{m_yIndex}");
		AroundObject.transform.parent = _1;
		AroundObject.transform.position = Vector3.zero;
		AroundObject.transform.localScale = Vector3.one;
		AroundObject.transform.rotation = Quaternion.Euler(Vector3.zero);
		MeshFilter meshFilter = AroundObject.GetComponent<MeshFilter>();
		if (meshFilter == null)
		{
			meshFilter = AroundObject.AddComponent<MeshFilter>();
		}
		MeshRenderer meshRenderer = AroundObject.GetComponent<MeshRenderer>();
		if (meshRenderer == null)
		{
			meshRenderer = AroundObject.AddComponent<MeshRenderer>();
		}
		meshRenderer.material = TileAroundMat;
		AroundObject.layer = 2;
		Mesh mesh = new Mesh
		{
			vertices = m_vertices,
			triangles = m_triangles,
			uv = m_uvs
		};
		meshFilter.mesh = mesh;
	}

	private void CaculateMeshVertices()
	{
		Vector3 position = transform.position;
		Vector3 vector = new Vector3(position.x, 0f, position.z);
		for (int i = 0; i < 8; i++)
		{
			m_vertices[i] = vector + m_offsetDir[i] * 0.5f;
			m_vertices[i + 8] = position + m_offsetDir[i] * 0.5f;
		}
	}

	private void CaculateSlopeOffset()
	{
		float num = 0f;
		switch (m_slopeType)
		{
		case SlopeType.SlopeType_One:
			num = 0.5f;
			break;
		case SlopeType.SlopeType_Two_0:
		case SlopeType.SlopeType_Two_1:
			num = 0.25f;
			break;
		case SlopeType.SlopeType_Three_0:
		case SlopeType.SlopeType_Three_1:
		case SlopeType.SlopeType_Three_2:
			num = 1f / 6f;
			break;
		}
		if (!(Math.Abs(num) > 0.01f))
		{
			return;
		}
		int num2 = 0;
		for (int i = 8; i < 16; i++)
		{
			int num3 = i % 8 - num2;
			num3 = ((num3 >= 0) ? num3 : (num3 + 8));
			if (num3 >= 0 && num3 < 4)
			{
				m_vertices[i].y -= num;
			}
			else
			{
				m_vertices[i].y += num;
			}
		}
	}

	private void CaculateEdgeWeights()
	{
	}

	private void ReCaculateUv()
	{
		for (int i = 0; i < m_vertices.Length; i++)
		{
			m_uvs[i].x = m_vertices[i].y;
		}
	}
}
