using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SpriteText : MaskableGraphic
{
	[SerializeField]
	protected SpriteTextFont m_font;

	[SerializeField]
	protected float m_fontSize = 1f;

	[SerializeField]
	protected TextAnchor m_alignment;

	[SerializeField]
	protected string m_text;

	protected Vector2 m_preferedSize;

	protected int m_showCount;

	protected List<UIVertex> m_vList = new List<UIVertex>();

	protected List<UIVertex> m_tempList = new List<UIVertex>();

	private readonly UIVertex[] m_tempVerts = new UIVertex[4];

	public override Texture mainTexture
	{
		get
		{
			if (m_font != null && m_font.matertial != null && m_font.matertial.mainTexture != null)
			{
				return m_font.matertial.mainTexture;
			}
			if (m_Material != null)
			{
				return m_Material.mainTexture;
			}
			return base.mainTexture;
		}
	}

	public TextAnchor alignment
	{
		get
		{
			return m_alignment;
		}
		set
		{
			if (m_alignment != value)
			{
				m_alignment = value;
				SetVerticesDirty();
				SetLayoutDirty();
			}
		}
	}

	public string text
	{
		get
		{
			return m_text;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				if (!string.IsNullOrEmpty(m_text))
				{
					m_text = "";
					SetVerticesDirty();
				}
			}
			else if (m_text != value)
			{
				m_text = value;
				SetVerticesDirty();
				SetLayoutDirty();
			}
		}
	}

	private float fontSize => Mathf.Max(m_fontSize, 1f);

	protected override void UpdateGeometry()
	{
		if (m_font != null)
		{
			base.UpdateGeometry();
		}
	}

	protected void UpdatePreferedSize()
	{
		if (m_font == null || m_font.matertial == null)
		{
			return;
		}
		m_showCount = 0;
		m_vList.Clear();
		float num = 0f;
		float num2 = m_font.maxHeight * fontSize / m_font.fontSize;
		Vector2 zero = Vector2.zero;
		float num3 = mainTexture.width;
		float num4 = mainTexture.height;
		for (int i = 0; i < m_text.Length; i++)
		{
			if (!m_font.TryGetCharactorInfo(m_text.get_Chars(i), out var p))
			{
				continue;
			}
			Rect textureRect = p.sprite.textureRect;
			Vector2 vector = new Vector2(textureRect.xMax / num3, textureRect.yMax / num4);
			Vector2 vector2 = new Vector2(textureRect.xMin / num3, textureRect.yMin / num4);
			Vector2 vector3 = new Vector2(vector2.x, vector.y);
			Vector2 vector4 = new Vector2(vector.x, vector2.y);
			float num5 = textureRect.width * fontSize / m_font.fontSize;
			float num6 = textureRect.height * fontSize / m_font.fontSize;
			if (zero.x + num5 > rectTransform.rect.width)
			{
				num = Mathf.Max(zero.x, num);
				zero.x = 0f;
				if (zero.y + num2 > rectTransform.rect.height)
				{
					break;
				}
				zero.y -= num2;
				m_vList.AddRange(m_tempList);
				m_tempList.Clear();
			}
			Vector2 vector5 = new Vector2(zero.x + num5 / 2f, zero.y - num2 / 2f);
			float y = vector5.y + (0.5f + p.offsetY) * num6;
			float y2 = vector5.y - (0.5f + p.offsetY) * num6;
			float x = vector5.x - 0.5f * num5;
			float x2 = vector5.x + 0.5f * num5;
			UIVertex item = new UIVertex
			{
				position = new Vector3(x, y2),
				uv0 = vector2,
				color = color
			};
			m_tempList.Add(item);
			item = new UIVertex
			{
				position = new Vector3(x2, y2),
				uv0 = vector4,
				color = color
			};
			m_tempList.Add(item);
			item = new UIVertex
			{
				position = new Vector3(x2, y),
				uv0 = vector,
				color = color
			};
			m_tempList.Add(item);
			item = new UIVertex
			{
				position = new Vector3(x, y),
				uv0 = vector3,
				color = color
			};
			m_tempList.Add(item);
			zero.x += num5;
			m_showCount++;
		}
		if (zero.y + num2 <= rectTransform.rect.height)
		{
			m_vList.AddRange(m_tempList);
		}
		m_tempList.Clear();
		m_preferedSize = new Vector2(Mathf.Max(num, zero.x), num2 - zero.y);
	}

	protected Vector3 GetOffset()
	{
		Vector3 zero = Vector3.zero;
		int num = (int)m_alignment % 3;
		int num2 = (int)m_alignment / 3;
		switch (num)
		{
		case 0:
			zero.x = (0f - rectTransform.rect.width) / 2f;
			break;
		case 1:
			zero.x = (0f - m_preferedSize.x) / 2f;
			break;
		case 2:
			zero.x = rectTransform.rect.width / 2f - m_preferedSize.x;
			break;
		}
		switch (num2)
		{
		case 0:
			zero.y = rectTransform.rect.height / 2f;
			break;
		case 1:
			zero.y = m_preferedSize.y / 2f;
			break;
		case 2:
			zero.y = m_preferedSize.y - rectTransform.rect.height / 2f;
			break;
		}
		return zero;
	}

	protected override void OnPopulateMesh(VertexHelper p1)
	{
		if (m_font == null || m_font.matertial == null)
		{
			return;
		}
		UpdatePreferedSize();
		p1.Clear();
		int num = 0;
		Vector3 offset = GetOffset();
		for (int i = 0; i < m_vList.Count; i++)
		{
			UIVertex uIVertex = m_vList.get_Item(i);
			uIVertex.position += offset;
			m_tempVerts[i % 4] = uIVertex;
			if (i % 4 == 3)
			{
				p1.AddUIVertexQuad(m_tempVerts);
				num++;
				if (num == m_showCount)
				{
					break;
				}
			}
		}
	}
}
