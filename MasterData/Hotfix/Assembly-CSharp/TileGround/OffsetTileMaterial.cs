using System.Collections.Generic;
using UnityEngine;

namespace TileGround;

[DisallowMultipleComponent]
[ExecuteInEditMode]
public class OffsetTileMaterial : MonoBehaviour
{
	public float planeScaleInLightmap = 2f;

	public float tileSize = 1.8f;

	public Vector2 count = new Vector2(0f, 0f);

	public Material mat;

	public bool useTerrainPositionAndSize;

	public Vector4 terrainPositionAndSize;

	[JDIMOFDFJIA]
	[SerializeField]
	public Vector4 offsetAndCount = new Vector4(0f, 0f, 1f / 18f, 1f / 18f);

	public List<Bounds> splitTerrainBoundsList;

	public List<OffsetTerrainSplit> offsetTerrainSplitList;

	private void OnDisable()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error near IL_0003: Unknown opcode: 0xEF*/;
	}

	private void OnEnable()
	{
		OffsetTileMaterial[] array = Object.FindObjectsOfType<OffsetTileMaterial>();
		if (array != null && array.Length > 1)
		{
			Debug.LogError("OffsetSimMaterial 已经有了不能在添加");
			Object.DestroyImmediate(this);
		}
	}

	private void Start()
	{
		MFNKPAGGGAO();
	}

	public void MFNKPAGGGAO()
	{
		if (mat != null)
		{
			if (useTerrainPositionAndSize)
			{
				offsetAndCount.x = terrainPositionAndSize.x;
				offsetAndCount.y = terrainPositionAndSize.y;
				offsetAndCount.z = 1f / terrainPositionAndSize.z;
				offsetAndCount.w = 1f / terrainPositionAndSize.w;
			}
			else
			{
				offsetAndCount.x = transform.position.x;
				offsetAndCount.y = transform.position.z;
				offsetAndCount.z = 1f / (count.x * tileSize);
				offsetAndCount.w = 1f / (count.y * tileSize);
			}
			mat.SetFloat("_UseWorldPositionUV", 1f);
			mat.SetVector("_WorldUVScaleOffsetAndCount", offsetAndCount);
		}
	}

	public void DMPPBFPFMHH()
	{
		offsetAndCount = new Vector4(0f, 0f, 1f / 18f, 1f / 18f);
		mat.SetVector("_WorldUVScaleOffsetAndCount", offsetAndCount);
	}

	private void OnDestroy()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error near IL_0003: Unknown opcode: 0xEF*/;
	}
}
