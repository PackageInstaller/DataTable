using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using UnityEngine;
using UnityEngine.Rendering.Azur;
using UnityEngine.UI;

namespace Lens.Framework.UI;

[ExecuteInEditMode]
public class LOutLine : BaseMeshEffect
{
	public Color OutlineColor = Color.white;

	[Range(0f, 6f)]
	public int OutlineWidth;

	private static List<UIVertex> m_VetexList = new List<UIVertex>();

	private Material m_NewMaterial;

	protected override void OnEnable()
	{
		base.OnEnable();
		SetMat();
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (m_NewMaterial != null)
		{
			AssetManager.Instance.DestroyNewAsset(ref m_NewMaterial);
		}
	}

	private void SetMat()
	{
		if (graphic == null)
		{
			return;
		}
		if (graphic.material == null || graphic.material.name != "Lens Render Pipeline/UI/Text/NewOutLine")
		{
			AzurRendererData azurRendererData = UniversalRenderPipeline.asset.sceneRendererData as AzurRendererData;
			if (azurRendererData != null && azurRendererData.shaders.newoutline != null)
			{
				Shader newoutline = azurRendererData.shaders.newoutline;
				if (m_NewMaterial != null)
				{
					AssetManager.Instance.DestroyNewAsset(ref m_NewMaterial);
				}
				m_NewMaterial = AssetManager.Instance.NewMaterial("LOutLine", newoutline);
				graphic.material = m_NewMaterial;
			}
		}
		if ((bool)graphic.canvas)
		{
			AdditionalCanvasShaderChannels additionalShaderChannels = graphic.canvas.additionalShaderChannels;
			AdditionalCanvasShaderChannels additionalCanvasShaderChannels = AdditionalCanvasShaderChannels.Tangent;
			if ((additionalShaderChannels & additionalCanvasShaderChannels) != additionalCanvasShaderChannels)
			{
				graphic.canvas.additionalShaderChannels |= additionalCanvasShaderChannels;
			}
			additionalCanvasShaderChannels = AdditionalCanvasShaderChannels.TexCoord1;
			if ((additionalShaderChannels & additionalCanvasShaderChannels) != additionalCanvasShaderChannels)
			{
				graphic.canvas.additionalShaderChannels |= additionalCanvasShaderChannels;
			}
		}
		_Refresh();
	}

	private void _Refresh()
	{
		graphic.material.SetColor("_OutlineColor", OutlineColor);
		graphic.SetAllDirty();
	}

	public override void ModifyMesh(VertexHelper vh)
	{
		vh.GetUIVertexStream(m_VetexList);
		_ProcessVertices();
		vh.Clear();
		vh.AddUIVertexTriangleStream(m_VetexList);
	}

	private void _ProcessVertices()
	{
		float num = (((bool)graphic && (bool)graphic.canvas) ? ((float)OutlineWidth * graphic.canvas.scaleFactor) : ((float)OutlineWidth));
		graphic.material.SetFloat("_OutlineWidth", num);
		int i = 0;
		for (int num2 = m_VetexList.Count - 3; i <= num2; i += 3)
		{
			UIVertex pVertex = m_VetexList.get_Item(i);
			UIVertex pVertex2 = m_VetexList.get_Item(i + 1);
			UIVertex pVertex3 = m_VetexList.get_Item(i + 2);
			float num3 = _Min(pVertex.position.x, pVertex2.position.x, pVertex3.position.x);
			float num4 = _Min(pVertex.position.y, pVertex2.position.y, pVertex3.position.y);
			float num5 = _Max(pVertex.position.x, pVertex2.position.x, pVertex3.position.x);
			float num6 = _Max(pVertex.position.y, pVertex2.position.y, pVertex3.position.y);
			Vector2 pPosCenter = new Vector2(num3 + num5, num4 + num6) * 0.5f;
			Vector2 vector = pVertex.position;
			Vector2 vector2 = pVertex2.position;
			Vector2 vector3 = pVertex3.position;
			Vector2 pTriangleX;
			Vector2 pTriangleY;
			Vector2 pUVX;
			Vector2 pUVY;
			if (Mathf.Abs(Vector2.Dot((vector2 - vector).normalized, Vector2.right)) > Mathf.Abs(Vector2.Dot((vector3 - vector2).normalized, Vector2.right)))
			{
				pTriangleX = vector2 - vector;
				pTriangleY = vector3 - vector2;
				pUVX = pVertex2.uv0 - pVertex.uv0;
				pUVY = pVertex3.uv0 - pVertex2.uv0;
			}
			else
			{
				pTriangleX = vector3 - vector2;
				pTriangleY = vector2 - vector;
				pUVX = pVertex3.uv0 - pVertex2.uv0;
				pUVY = pVertex2.uv0 - pVertex.uv0;
			}
			Vector2 pUVOriginMin = _Min(pVertex.uv0, pVertex2.uv0, pVertex3.uv0);
			Vector2 vector4 = _Max(pVertex.uv0, pVertex2.uv0, pVertex3.uv0);
			Vector4 pUVOriginMax = new Vector4(0f, 0f, vector4.x, vector4.y);
			pVertex = _SetNewPosAndUV(pVertex, num, pPosCenter, pTriangleX, pTriangleY, pUVX, pUVY, pUVOriginMin, pUVOriginMax);
			pVertex2 = _SetNewPosAndUV(pVertex2, num, pPosCenter, pTriangleX, pTriangleY, pUVX, pUVY, pUVOriginMin, pUVOriginMax);
			pVertex3 = _SetNewPosAndUV(pVertex3, num, pPosCenter, pTriangleX, pTriangleY, pUVX, pUVY, pUVOriginMin, pUVOriginMax);
			m_VetexList.set_Item(i, pVertex);
			m_VetexList.set_Item(i + 1, pVertex2);
			m_VetexList.set_Item(i + 2, pVertex3);
		}
	}

	private static UIVertex _SetNewPosAndUV(UIVertex pVertex, float pOutLineWidth, Vector2 pPosCenter, Vector2 pTriangleX, Vector2 pTriangleY, Vector2 pUVX, Vector2 pUVY, Vector2 pUVOriginMin, Vector4 pUVOriginMax)
	{
		Vector3 position = pVertex.position;
		float num = ((position.x > pPosCenter.x) ? pOutLineWidth : (0f - pOutLineWidth));
		float num2 = ((position.y > pPosCenter.y) ? pOutLineWidth : (0f - pOutLineWidth));
		position.x += num;
		position.y += num2;
		pVertex.position = position;
		Vector2 vector = pVertex.uv0;
		vector += pUVX / pTriangleX.magnitude * num * ((Vector2.Dot(pTriangleX, Vector2.right) > 0f) ? 1 : (-1));
		vector += pUVY / pTriangleY.magnitude * num2 * ((Vector2.Dot(pTriangleY, Vector2.up) > 0f) ? 1 : (-1));
		pVertex.uv0 = vector;
		pVertex.uv1 = pUVOriginMin;
		pVertex.tangent = pUVOriginMax;
		return pVertex;
	}

	private static float _Min(float pA, float pB, float pC)
	{
		return Mathf.Min(Mathf.Min(pA, pB), pC);
	}

	private static float _Max(float pA, float pB, float pC)
	{
		return Mathf.Max(Mathf.Max(pA, pB), pC);
	}

	private static Vector2 _Min(Vector2 pA, Vector2 pB, Vector2 pC)
	{
		return new Vector2(_Min(pA.x, pB.x, pC.x), _Min(pA.y, pB.y, pC.y));
	}

	private static Vector2 _Max(Vector2 pA, Vector2 pB, Vector2 pC)
	{
		return new Vector2(_Max(pA.x, pB.x, pC.x), _Max(pA.y, pB.y, pC.y));
	}
}
