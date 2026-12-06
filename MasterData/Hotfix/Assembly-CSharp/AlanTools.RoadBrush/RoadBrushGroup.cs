using System;
using UnityEngine;

namespace AlanTools.RoadBrush;

[DisallowMultipleComponent]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public sealed class RoadBrushGroup : MonoBehaviour
{
	public Material material;

	[HideInInspector]
	public string meshAssetId;

	public RoadMeshAsset meshAsset;

	[HideInInspector]
	public Texture2D controlMap;

	[HideInInspector]
	public int authoringVersion;

	[NonSerialized]
	private bool OMKFCPGLMCP;

	public void DLKBCIHOKAO()
	{
		if (controlMap == null && !OMKFCPGLMCP)
		{
			return;
		}
		MeshRenderer component = GetComponent<MeshRenderer>();
		if (!(component == null))
		{
			MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
			component.GetPropertyBlock(materialPropertyBlock);
			Texture texture;
			if (controlMap != null)
			{
				texture = controlMap;
			}
			else
			{
				texture = ((material != null && material.HasProperty("_Control")) ? material.GetTexture("_Control") : null);
			}
			materialPropertyBlock.SetTexture("_Control", (texture != null) ? texture : Texture2D.whiteTexture);
			component.SetPropertyBlock(materialPropertyBlock);
			OMKFCPGLMCP = controlMap != null;
		}
	}

	private unsafe void OnEnable()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ < (int)(*(long*)(nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public RoadBrushGroup()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private unsafe void OnValidate()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ < (int)(*(long*)(nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
