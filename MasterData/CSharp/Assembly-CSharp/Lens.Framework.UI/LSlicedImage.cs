using UnityEngine;
using UnityEngine.Sprites;
using UnityEngine.UI;

namespace Lens.Framework.UI;

public class LSlicedImage : LImage
{
	[Header("排列设置")]
	[SerializeField]
	private bool m_Vertical;

	[SerializeField]
	private bool m_Indent;

	[SerializeField]
	private float m_Spacing;

	[SerializeField]
	private int m_EmptyFrequency;

	public bool vertical
	{
		get
		{
			return m_Vertical;
		}
		set
		{
			if (m_Vertical != value)
			{
				m_Vertical = value;
				SetVerticesDirty();
			}
		}
	}

	public bool indent
	{
		get
		{
			return m_Indent;
		}
		set
		{
			if (m_Indent != value)
			{
				m_Indent = value;
				SetVerticesDirty();
			}
		}
	}

	public float spacing
	{
		get
		{
			return m_Spacing;
		}
		set
		{
			if (Mathf.Abs(m_Spacing - value) > float.Epsilon)
			{
				m_Spacing = value;
				SetVerticesDirty();
			}
		}
	}

	public int emptyFrequency
	{
		get
		{
			return m_EmptyFrequency;
		}
		set
		{
			if (m_EmptyFrequency != value)
			{
				m_EmptyFrequency = value;
				SetVerticesDirty();
			}
		}
	}

	protected override void OnPopulateMesh(VertexHelper vh)
	{
		if (overrideSprite == null)
		{
			base.OnPopulateMesh(vh);
			return;
		}
		vh.Clear();
		Rect rect = rectTransform.rect;
		Vector2 spriteSize = GetSpriteSize();
		if (m_Vertical)
		{
			DrawVertical(vh, rect, spriteSize);
		}
		else
		{
			DrawHorizontal(vh, rect, spriteSize);
		}
	}

	private Vector2 GetSpriteSize()
	{
		return new Vector2(overrideSprite.rect.width / pixelsPerUnit, overrideSprite.rect.height / pixelsPerUnit);
	}

	private void DrawHorizontal(VertexHelper vh, Rect rect, Vector2 spriteSize)
	{
		float num = spriteSize.x + m_Spacing;
		int num2 = CalculateCount(rect.width, num, m_Indent, spriteSize.x);
		float num3 = rect.xMin + (m_Indent ? (spriteSize.x * 0.5f + m_Spacing) : 0f);
		float y = rect.yMax - spriteSize.y;
		for (int i = 0; i < num2; i++)
		{
			if (m_EmptyFrequency <= 0 || (i + 1) % m_EmptyFrequency != 0)
			{
				AddQuad(vh, new Vector2(num3 + (float)i * num, y), spriteSize);
			}
		}
	}

	private void DrawVertical(VertexHelper vh, Rect rect, Vector2 spriteSize)
	{
		float num = spriteSize.y + m_Spacing;
		int num2 = CalculateCount(rect.height, num, m_Indent, spriteSize.y);
		float xMin = rect.xMin;
		float num3 = rect.yMax - (m_Indent ? (spriteSize.y * 0.5f + m_Spacing) : 0f) - spriteSize.y;
		for (int i = 0; i < num2; i++)
		{
			if (m_EmptyFrequency <= 0 || (i + 1) % m_EmptyFrequency != 0)
			{
				AddQuad(vh, new Vector2(xMin, num3 - (float)i * num), spriteSize);
			}
		}
	}

	private int CalculateCount(float areaSize, float renderSize, bool indent, float spriteSize)
	{
		if (indent)
		{
			float num = areaSize - (spriteSize * 0.5f + m_Spacing);
			return Mathf.Max(0, Mathf.FloorToInt(num / renderSize) + 1);
		}
		return Mathf.Max(0, Mathf.FloorToInt((areaSize + m_Spacing) / renderSize));
	}

	private void AddQuad(VertexHelper vh, Vector2 position, Vector2 size)
	{
		Vector4 outerUV = DataUtility.GetOuterUV(overrideSprite);
		int currentVertCount = vh.currentVertCount;
		vh.AddVert(new Vector3(position.x, position.y), color, new Vector2(outerUV.x, outerUV.y));
		vh.AddVert(new Vector3(position.x + size.x, position.y), color, new Vector2(outerUV.z, outerUV.y));
		vh.AddVert(new Vector3(position.x + size.x, position.y + size.y), color, new Vector2(outerUV.z, outerUV.w));
		vh.AddVert(new Vector3(position.x, position.y + size.y), color, new Vector2(outerUV.x, outerUV.w));
		vh.AddTriangle(currentVertCount, currentVertCount + 1, currentVertCount + 2);
		vh.AddTriangle(currentVertCount, currentVertCount + 2, currentVertCount + 3);
	}
}
