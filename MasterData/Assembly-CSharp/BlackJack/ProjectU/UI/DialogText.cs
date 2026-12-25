using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

[AddComponentMenu("UI/DialogText")]
public class DialogText : Text
{
	private int m_diaplayCharacterCount = -1;

	private readonly UIVertex[] m_tempVerts = new UIVertex[4];

	public void SetDisplayCharacterCount(int p1)
	{
		if (p1 != m_diaplayCharacterCount)
		{
			m_diaplayCharacterCount = p1;
			SetVerticesDirty();
			SetLayoutDirty();
		}
	}

	public int GetDisplayCharacterCount()
	{
		return m_diaplayCharacterCount;
	}

	public int GetDisplayCharacterCountMax(string p1)
	{
		Vector2 size = rectTransform.rect.size;
		TextGenerationSettings generationSettings = GetGenerationSettings(size);
		generationSettings.verticalOverflow = VerticalWrapMode.Overflow;
		cachedTextGenerator.Populate(p1, generationSettings);
		return cachedTextGenerator.characterCount - 1;
	}

	protected override void OnPopulateMesh(VertexHelper p1)
	{
		if (font == null)
		{
			return;
		}
		m_DisableFontTextureRebuiltCallback = true;
		Vector2 size = rectTransform.rect.size;
		TextGenerationSettings generationSettings = GetGenerationSettings(size);
		cachedTextGenerator.Populate(text, generationSettings);
		IList<UIVertex> list;
		if (m_diaplayCharacterCount >= cachedTextGenerator.characterCount)
		{
			TextGenerator textGenerator = new TextGenerator();
			TextGenerationSettings generationSettings2 = GetGenerationSettings(size);
			generationSettings2.verticalOverflow = VerticalWrapMode.Overflow;
			textGenerator.Populate(text.Substring(0, m_diaplayCharacterCount), generationSettings2);
			int num = textGenerator.lineCount - cachedTextGenerator.lineCount;
			int num2 = 0;
			for (int i = 0; i < num; i++)
			{
				num2 += textGenerator.lines.get_Item(i).height;
			}
			list = new List<UIVertex>();
			for (int j = textGenerator.lines.get_Item(num).startCharIdx * 4; j < textGenerator.vertexCount; j++)
			{
				UIVertex item = new UIVertex
				{
					color = textGenerator.verts.get_Item(j).color,
					normal = textGenerator.verts.get_Item(j).normal,
					position = textGenerator.verts.get_Item(j).position + new Vector3(0f, num2, 0f),
					tangent = textGenerator.verts.get_Item(j).tangent,
					uv0 = textGenerator.verts.get_Item(j).uv0,
					uv1 = textGenerator.verts.get_Item(j).uv1,
					uv2 = textGenerator.verts.get_Item(j).uv2,
					uv3 = textGenerator.verts.get_Item(j).uv3
				};
				list.Add(item);
			}
		}
		else
		{
			list = cachedTextGenerator.verts;
		}
		Rect rect = rectTransform.rect;
		Vector2 textAnchorPivot = Text.GetTextAnchorPivot(alignment);
		Vector2 zero = Vector2.zero;
		zero.x = Mathf.Lerp(rect.xMin, rect.xMax, textAnchorPivot.x);
		zero.y = Mathf.Lerp(rect.yMin, rect.yMax, textAnchorPivot.y);
		Vector2 vector = PixelAdjustPoint(zero) - zero;
		float num3 = 1f / pixelsPerUnit;
		int num4 = list.Count - 4;
		int num5 = 0;
		p1.Clear();
		if (vector != Vector2.zero)
		{
			for (int k = 0; k < num4; k++)
			{
				int num6 = k & 3;
				m_tempVerts[num6] = list.get_Item(k);
				m_tempVerts[num6].position *= num3;
				m_tempVerts[num6].position.x += vector.x;
				m_tempVerts[num6].position.y += vector.y;
				if (num6 != 3)
				{
					continue;
				}
				if (m_diaplayCharacterCount >= 0 && (double)Math.Abs(m_tempVerts[0].position.x - m_tempVerts[1].position.x) > 1E-05)
				{
					num5++;
					if (num5 >= m_diaplayCharacterCount)
					{
						break;
					}
				}
				p1.AddUIVertexQuad(m_tempVerts);
			}
		}
		else
		{
			for (int l = 0; l < num4; l++)
			{
				int num7 = l & 3;
				m_tempVerts[num7] = list.get_Item(l);
				m_tempVerts[num7].position *= num3;
				if (num7 != 3)
				{
					continue;
				}
				if (m_diaplayCharacterCount >= 0 && (double)Math.Abs(m_tempVerts[0].position.x - m_tempVerts[1].position.x) > 1E-05)
				{
					if (num5 >= m_diaplayCharacterCount)
					{
						break;
					}
					num5++;
				}
				p1.AddUIVertexQuad(m_tempVerts);
			}
		}
		m_DisableFontTextureRebuiltCallback = false;
	}
}
