using System.Collections.Generic;
using UnityEngine;

public class TerrainBlockManager : MonoBehaviour
{
	public int TileNum;

	public Material[] BlockMaterials;

	public Material BlendMaterial;

	public List<Vector4> tillingOffsetArray;

	public List<float> normalScaleArray;

	public MeshRenderer[] BlockRenderers;

	public Vector2Int[] PreComputeIndex;

	public int[] LevelControl;

	public Vector2 BorderMin;

	public Vector2 BorderSize;

	private Camera m_Camera;

	private Dictionary<int, MeshRenderer> m_CurrentNearBlocks;

	private void Awake()
	{
		m_CurrentNearBlocks = new Dictionary<int, MeshRenderer>(64);
	}

	private void Start()
	{
		for (int i = 0; i < BlockRenderers.Length; i++)
		{
			BlockMaterials[i] = BlockRenderers[i].sharedMaterial;
		}
	}

	public void InitPreComputeInfo()
	{
		if (TileNum < 8)
		{
			return;
		}
		PreComputeIndex = new Vector2Int[41];
		LevelControl = new int[3];
		LevelControl[0] = 13;
		LevelControl[1] = 25;
		LevelControl[2] = PreComputeIndex.Length;
		int num = 0;
		for (int i = -2; i < 3; i++)
		{
			for (int j = Mathf.Abs(i) - 2; j < 3 - Mathf.Abs(i); j++)
			{
				PreComputeIndex[num++] = new Vector2Int(i, j);
			}
		}
		for (int k = -3; k < 4; k++)
		{
			int num2 = Mathf.Abs(k) - 3;
			PreComputeIndex[num++] = new Vector2Int(k, num2);
			if (num2 != 0)
			{
				PreComputeIndex[num++] = new Vector2Int(k, -num2);
			}
		}
		for (int l = -4; l < 5; l++)
		{
			int num3 = Mathf.Abs(l) - 4;
			PreComputeIndex[num++] = new Vector2Int(l, num3);
			if (num3 != 0)
			{
				PreComputeIndex[num++] = new Vector2Int(l, -num3);
			}
		}
	}

	private void FixedUpdate()
	{
		if (tillingOffsetArray != null && tillingOffsetArray.Count > 0)
		{
			BlendMaterial.SetVectorArray("_TillingOffsetArray", tillingOffsetArray);
		}
		if (normalScaleArray != null && normalScaleArray.Count > 0)
		{
			BlendMaterial.SetFloatArray("_NormalScaleArray", normalScaleArray);
		}
		if (PreComputeIndex == null)
		{
			return;
		}
		if (m_Camera == null)
		{
			m_Camera = Camera.main;
		}
		if (m_Camera == null)
		{
			return;
		}
		foreach (KeyValuePair<int, MeshRenderer> currentNearBlock in m_CurrentNearBlocks)
		{
			currentNearBlock.Value.sharedMaterial = BlockMaterials[currentNearBlock.Key];
		}
		m_CurrentNearBlocks.Clear();
		Vector2 vector = new Vector2(m_Camera.transform.position.x, m_Camera.transform.position.z);
		vector = (vector - BorderMin) / BorderSize;
		vector = TileNum * vector;
		Vector2Int vector2Int = Vector2Int.RoundToInt(vector);
		for (int i = 0; i < LevelControl[1]; i++)
		{
			Vector2Int pos = PreComputeIndex[i] + vector2Int;
			if (IsValid(pos))
			{
				int index = GetIndex(pos);
				m_CurrentNearBlocks.Add(index, BlockRenderers[index]);
			}
		}
		foreach (KeyValuePair<int, MeshRenderer> currentNearBlock2 in m_CurrentNearBlocks)
		{
			currentNearBlock2.Value.sharedMaterial = BlendMaterial;
		}
	}

	private bool IsValid(Vector2Int pos)
	{
		if (-1 < pos.x && pos.x < TileNum + 1 && -1 < pos.y)
		{
			return pos.y < TileNum + 1;
		}
		return false;
	}

	private int GetIndex(Vector2Int pos)
	{
		return pos.x * TileNum + pos.y;
	}

	public void SetTerrainArrayData(TerrainTextureArrayInfo terrainArray)
	{
		BlendMaterial.SetTexture("_IDMap", terrainArray.IDMap);
		BlendMaterial.SetTexture("_AlbedoArray", terrainArray.albedoArray);
		BlendMaterial.SetTexture("_NormalArray", terrainArray.normalArray);
		BlendMaterial.SetTexture("_MaskArray", terrainArray.maskArray);
		tillingOffsetArray = terrainArray.tillOffset;
		normalScaleArray = terrainArray.normalScale;
	}
}
