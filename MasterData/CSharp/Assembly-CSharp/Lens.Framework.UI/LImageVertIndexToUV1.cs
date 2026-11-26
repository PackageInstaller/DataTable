using UnityEngine;
using UnityEngine.UI;

namespace Lens.Framework.UI;

public class LImageVertIndexToUV1 : BaseMeshEffect
{
	public enum SelectionEnum
	{
		TexCoord1,
		TexCoord3
	}

	public bool autoAddShaderChannel = true;

	public SelectionEnum ChooseUVMode;

	[Header("Override UV")]
	public bool useCustomUVValue;

	public Vector2 customUVValue = Vector2.zero;

	[Header("Battle Text")]
	public bool useBattleText;

	public float TextIndex;

	private int chooseUVMode => (int)ChooseUVMode;

	protected override void OnEnable()
	{
		base.OnEnable();
		if (!autoAddShaderChannel)
		{
			return;
		}
		Canvas canvas = graphic.canvas;
		if (!canvas)
		{
			return;
		}
		AdditionalCanvasShaderChannels additionalShaderChannels = canvas.additionalShaderChannels;
		switch (chooseUVMode)
		{
		case 0:
			if ((additionalShaderChannels & AdditionalCanvasShaderChannels.TexCoord1) == 0)
			{
				canvas.additionalShaderChannels |= AdditionalCanvasShaderChannels.TexCoord1;
			}
			break;
		case 1:
			if ((additionalShaderChannels & AdditionalCanvasShaderChannels.TexCoord3) == 0)
			{
				canvas.additionalShaderChannels |= AdditionalCanvasShaderChannels.TexCoord3;
			}
			break;
		}
	}

	public override void ModifyMesh(VertexHelper vh)
	{
		if (!IsActive())
		{
			return;
		}
		UIVertex vertex = default;
		for (int i = 0; i < vh.currentVertCount; i++)
		{
			switch (chooseUVMode)
			{
			case 0:
				vh.PopulateUIVertex(ref vertex, i);
				if (useCustomUVValue)
				{
					vertex.uv1.x = customUVValue.x;
					vertex.uv1.y = customUVValue.y;
				}
				else if (useBattleText)
				{
					vertex.uv1.x = 0f;
					vertex.uv1.y = 1.03125f - 0.0625f * TextIndex;
				}
				else
				{
					vertex.uv1.x = i >> 1;
					vertex.uv1.y = (i >> 1) ^ (i & 1);
				}
				vh.SetUIVertex(vertex, i);
				break;
			case 1:
				vh.PopulateUIVertex(ref vertex, i);
				if (useCustomUVValue)
				{
					vertex.uv3.x = customUVValue.x;
					vertex.uv3.y = customUVValue.y;
				}
				else if (useBattleText)
				{
					vertex.uv3.x = 0f;
					vertex.uv3.y = 1.03125f - 0.0625f * TextIndex;
				}
				else
				{
					vertex.uv3.x = i >> 1;
					vertex.uv3.y = (i >> 1) ^ (i & 1);
				}
				vh.SetUIVertex(vertex, i);
				break;
			}
		}
	}
}
