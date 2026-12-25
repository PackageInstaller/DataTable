using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TextFixedSize : Text
{
	private readonly UIVertex[] m_TempVerts = new UIVertex[4];

	public new float pixelsPerUnit => (float)font.fontSize / (float)fontSize;

	protected override void OnPopulateMesh(VertexHelper p1)
	{
		if (font == null)
		{
			return;
		}
		m_DisableFontTextureRebuiltCallback = true;
		Vector2 size = rectTransform.rect.size;
		TextGenerationSettings generationSettings = GetGenerationSettings(size);
		cachedTextGenerator.PopulateWithErrors(text, generationSettings, gameObject);
		IList<UIVertex> verts = cachedTextGenerator.verts;
		float num = 1f / pixelsPerUnit;
		int count = verts.Count;
		if (count <= 0)
		{
			p1.Clear();
			return;
		}
		Vector2 vector = new Vector2(verts.get_Item(0).position.x, verts.get_Item(0).position.y) * num;
		vector = PixelAdjustPoint(vector) - vector;
		p1.Clear();
		if (vector != Vector2.zero)
		{
			for (int i = 0; i < count; i++)
			{
				int num2 = i & 3;
				m_TempVerts[num2] = verts.get_Item(i);
				m_TempVerts[num2].position *= num;
				m_TempVerts[num2].position.x += vector.x;
				m_TempVerts[num2].position.y += vector.y;
				if (num2 == 3)
				{
					p1.AddUIVertexQuad(m_TempVerts);
				}
			}
		}
		else
		{
			for (int j = 0; j < count; j++)
			{
				int num3 = j & 3;
				m_TempVerts[num3] = verts.get_Item(j);
				m_TempVerts[num3].position *= num;
				if (num3 == 3)
				{
					p1.AddUIVertexQuad(m_TempVerts);
				}
			}
		}
		m_DisableFontTextureRebuiltCallback = false;
	}

	public new TextGenerationSettings GetGenerationSettings(Vector2 p1)
	{
		TextGenerationSettings result = new TextGenerationSettings
		{
			generationExtents = p1
		};
		if (font != null && font.dynamic)
		{
			result.fontSize = fontSize;
			result.resizeTextMinSize = fontSize;
			result.resizeTextMaxSize = fontSize;
		}
		result.textAnchor = alignment;
		result.alignByGeometry = alignByGeometry;
		result.scaleFactor = pixelsPerUnit;
		result.color = color;
		result.font = font;
		result.pivot = rectTransform.pivot;
		result.richText = false;
		result.lineSpacing = lineSpacing;
		result.fontStyle = fontStyle;
		result.resizeTextForBestFit = false;
		result.updateBounds = false;
		result.horizontalOverflow = horizontalOverflow;
		result.verticalOverflow = verticalOverflow;
		return result;
	}
}
