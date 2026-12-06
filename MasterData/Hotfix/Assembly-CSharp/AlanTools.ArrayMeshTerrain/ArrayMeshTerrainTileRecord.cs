using System;
using System.Collections.Generic;
using UnityEngine;

namespace AlanTools.ArrayMeshTerrain;

[ExecuteAlways]
[DisallowMultipleComponent]
public sealed class ArrayMeshTerrainTileRecord : MonoBehaviour
{
	[Serializable]
	public sealed class LayerTextureSource
	{
		public int layerIndex;

		public string diffuseGuid;

		public string normalGuid;

		public string terrainLayerGuid;

		public LayerTextureSource()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	[Serializable]
	public sealed class LayerTextureSources
	{
		public int version = 1;

		public LayerTextureSource[] Terrainlayers = new LayerTextureSource[0];
	}

	public const int MaxSlots = 8;

	[HideInInspector]
	[SerializeField]
	public string LayerSourcesJson;

	[SerializeField]
	public int Tx;

	[SerializeField]
	public int Tz;

	[SerializeField]
	public int TerrainId;

	[SerializeField]
	public int TotalLayerCount;

	[SerializeField]
	public Vector2 TerrainSizeXZ;

	[SerializeField]
	public float TileSizeMetersX;

	[SerializeField]
	public float TileSizeMetersZ;

	[SerializeField]
	public byte LayerCount;

	[SerializeField]
	public byte Layer0 = byte.MaxValue;

	[SerializeField]
	public byte Layer1 = byte.MaxValue;

	[SerializeField]
	public byte Layer2 = byte.MaxValue;

	[SerializeField]
	public byte Layer3 = byte.MaxValue;

	[SerializeField]
	public byte Layer4 = byte.MaxValue;

	[SerializeField]
	public byte Layer5 = byte.MaxValue;

	[SerializeField]
	public byte Layer6 = byte.MaxValue;

	[SerializeField]
	public byte Layer7 = byte.MaxValue;

	[SerializeField]
	public byte Layer8 = byte.MaxValue;

	[SerializeField]
	public byte Layer9 = byte.MaxValue;

	[SerializeField]
	public byte Layer10 = byte.MaxValue;

	[SerializeField]
	public byte Layer11 = byte.MaxValue;

	[SerializeField]
	public byte Layer12 = byte.MaxValue;

	[SerializeField]
	public byte Layer13 = byte.MaxValue;

	[SerializeField]
	public byte Layer14 = byte.MaxValue;

	[SerializeField]
	public byte Layer15 = byte.MaxValue;

	[SerializeField]
	public int SliceStart;

	[SerializeField]
	public int MapCount;

	[SerializeField]
	public int Version;

	[NonSerialized]
	private bool LDGCGOIAMJF;

	private static readonly int LLKPICHCGOI = Shader.PropertyToID("_LayerCount");

	private static readonly int ALABDDJACAC = Shader.PropertyToID("_LayerIndices0");

	private static readonly int MGHLHFBJEGH = Shader.PropertyToID("_LayerIndices1");

	private static readonly int CCCOMLGMJLP = Shader.PropertyToID("_LayerIndices2");

	private static readonly int IOPFIBPFFNA = Shader.PropertyToID("_LayerIndices3");

	private static readonly int PDCEDMKHGJG = Shader.PropertyToID("_ChunkCoord");

	private static readonly int LFNOGEOABOL = Shader.PropertyToID("_TotalLayerCount");

	private static readonly int LBFNNHOLEGG = Shader.PropertyToID("_TerrainSizeXZ");

	private static readonly int DCBPKBFCBEC = Shader.PropertyToID("_SplatWeightSliceStart");

	private static readonly int OKCPKKCOIPL = Shader.PropertyToID("_SplatWeightMapCount");

	private static readonly int MAPOEGHMBLI = Shader.PropertyToID("_SlotDiffuseColor");

	private static readonly int EJNIPPHKIKF = Shader.PropertyToID("_SlotPbr");

	private static readonly int GONMONPEHPK = Shader.PropertyToID("_SlotUvMulAdd");

	[SerializeField]
	public Vector4[] SlotDiffuseColor = KFMLKKGFOBH(Vector4.one);

	[SerializeField]
	public Vector4[] SlotPbr = KFMLKKGFOBH(new Vector4(1f, 0f, 1f, 0f));

	[SerializeField]
	public Vector4[] SlotUvMulAdd = KFMLKKGFOBH(new Vector4(1f, 1f, 0f, 0f));

	public void FNIOHCBMLJJ(int GKEIMBHKFNL, int HIHGMCCHFLJ, IReadOnlyList<int> GMFPFFCOBAG)
	{
		Tx = GKEIMBHKFNL;
		Tz = HIHGMCCHFLJ;
		int num = Mathf.Clamp(GMFPFFCOBAG?.Count ?? 0, 0, 16);
		LayerCount = (byte)num;
		Layer0 = byte.MaxValue;
		Layer1 = byte.MaxValue;
		Layer2 = byte.MaxValue;
		Layer3 = byte.MaxValue;
		Layer4 = byte.MaxValue;
		Layer5 = byte.MaxValue;
		Layer6 = byte.MaxValue;
		Layer7 = byte.MaxValue;
		Layer8 = byte.MaxValue;
		Layer9 = byte.MaxValue;
		Layer10 = byte.MaxValue;
		Layer11 = byte.MaxValue;
		Layer12 = byte.MaxValue;
		Layer13 = byte.MaxValue;
		Layer14 = byte.MaxValue;
		Layer15 = byte.MaxValue;
		for (int i = 0; i < num; i++)
		{
			ODLANNCCLME(i, (byte)Mathf.Clamp(GMFPFFCOBAG.get_Item(i), 0, 255));
		}
	}

	private static Vector4[] KFMLKKGFOBH(Vector4 IPPLJAEKFGE)
	{
		Vector4[] array = new Vector4[8];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = IPPLJAEKFGE;
		}
		return array;
	}

	public void AEKDDEMECKG()
	{
		MeshRenderer component = GetComponent<MeshRenderer>();
		if (component == null)
		{
			return;
		}
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		int num = Mathf.Clamp(LayerCount, 0, 16);
		materialPropertyBlock.SetFloat(LLKPICHCGOI, num);
		materialPropertyBlock.SetFloat(LFNOGEOABOL, Mathf.Clamp(TotalLayerCount, 0, 16));
		materialPropertyBlock.SetVector(LBFNNHOLEGG, new Vector4(Mathf.Max(1E-06f, TerrainSizeXZ.x), Mathf.Max(1E-06f, TerrainSizeXZ.y), 0f, 0f));
		Vector4 value = Vector4.one * -1f;
		Vector4 value2 = Vector4.one * -1f;
		Vector4 value3 = Vector4.one * -1f;
		Vector4 value4 = Vector4.one * -1f;
		for (int i = 0; i < num; i++)
		{
			int num2 = NBKKONLBBOC(i);
			if (i < 4)
			{
				value.set_Item(i, (float)num2);
			}
			else if (i < 8)
			{
				value2.set_Item(i - 4, (float)num2);
			}
			else if (i < 12)
			{
				value3.set_Item(i - 8, (float)num2);
			}
			else
			{
				value4.set_Item(i - 12, (float)num2);
			}
		}
		materialPropertyBlock.SetVector(ALABDDJACAC, value);
		materialPropertyBlock.SetVector(MGHLHFBJEGH, value2);
		materialPropertyBlock.SetVector(CCCOMLGMJLP, value3);
		materialPropertyBlock.SetVector(IOPFIBPFFNA, value4);
		materialPropertyBlock.SetVector(PDCEDMKHGJG, new Vector4(Tx, Tz, TerrainId, 0f));
		materialPropertyBlock.SetFloat(DCBPKBFCBEC, SliceStart);
		materialPropertyBlock.SetFloat(OKCPKKCOIPL, Mathf.Clamp(MapCount, 1, 2));
		if (SlotDiffuseColor != null && SlotDiffuseColor.Length == 8)
		{
			materialPropertyBlock.SetVectorArray(MAPOEGHMBLI, SlotDiffuseColor);
			materialPropertyBlock.SetVectorArray(EJNIPPHKIKF, SlotPbr);
			materialPropertyBlock.SetVectorArray(GONMONPEHPK, SlotUvMulAdd);
		}
		component.SetPropertyBlock(materialPropertyBlock);
	}

	private void ODLANNCCLME(int JFDBEBMJNEE, byte IMBDBDFDNLH)
	{
		switch (JFDBEBMJNEE)
		{
		case 0:
			Layer0 = IMBDBDFDNLH;
			break;
		case 1:
			Layer1 = IMBDBDFDNLH;
			break;
		case 2:
			Layer2 = IMBDBDFDNLH;
			break;
		case 3:
			Layer3 = IMBDBDFDNLH;
			break;
		case 4:
			Layer4 = IMBDBDFDNLH;
			break;
		case 5:
			Layer5 = IMBDBDFDNLH;
			break;
		case 6:
			Layer6 = IMBDBDFDNLH;
			break;
		case 7:
			Layer7 = IMBDBDFDNLH;
			break;
		case 8:
			Layer8 = IMBDBDFDNLH;
			break;
		case 9:
			Layer9 = IMBDBDFDNLH;
			break;
		case 10:
			Layer10 = IMBDBDFDNLH;
			break;
		case 11:
			Layer11 = IMBDBDFDNLH;
			break;
		case 12:
			Layer12 = IMBDBDFDNLH;
			break;
		case 13:
			Layer13 = IMBDBDFDNLH;
			break;
		case 14:
			Layer14 = IMBDBDFDNLH;
			break;
		case 15:
			Layer15 = IMBDBDFDNLH;
			break;
		}
	}

	private void OnValidate()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xEE*/;
	}

	public int NBKKONLBBOC(int JFDBEBMJNEE)
	{
		return JFDBEBMJNEE switch
		{
			0 => Layer0, 
			1 => Layer1, 
			2 => Layer2, 
			3 => Layer3, 
			4 => Layer4, 
			5 => Layer5, 
			6 => Layer6, 
			7 => Layer7, 
			8 => Layer8, 
			9 => Layer9, 
			10 => Layer10, 
			11 => Layer11, 
			12 => Layer12, 
			13 => Layer13, 
			14 => Layer14, 
			15 => Layer15, 
			_ => 255, 
		};
	}

	public void JIJDFDLGGMI(Vector4[] DCIABEOODHD, Vector4[] KMBEHMCGIFD, Vector4[] FKGBIPFPLDL)
	{
		if (SlotDiffuseColor == null || SlotDiffuseColor.Length != 8)
		{
			SlotDiffuseColor = new Vector4[8];
		}
		if (SlotPbr == null || SlotPbr.Length != 8)
		{
			SlotPbr = new Vector4[8];
		}
		if (SlotUvMulAdd == null || SlotUvMulAdd.Length != 8)
		{
			SlotUvMulAdd = new Vector4[8];
		}
		OHEODDGNAJJ(SlotDiffuseColor, DCIABEOODHD);
		OHEODDGNAJJ(SlotPbr, KMBEHMCGIFD);
		OHEODDGNAJJ(SlotUvMulAdd, FKGBIPFPLDL);
	}

	private void OnEnable()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xEE*/;
	}

	private static void OHEODDGNAJJ(Vector4[] DMBANKANKKK, Vector4[] IKFIGPANENK)
	{
		int num = ((IKFIGPANENK != null) ? Mathf.Min(DMBANKANKKK.Length, IKFIGPANENK.Length) : 0);
		for (int i = 0; i < num; i++)
		{
			DMBANKANKKK[i] = IKFIGPANENK[i];
		}
	}

	private void BOJFCKCBIGK()
	{
		if (Application.isPlaying)
		{
			AEKDDEMECKG();
		}
	}
}
