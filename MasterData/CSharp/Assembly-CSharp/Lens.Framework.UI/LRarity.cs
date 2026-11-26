using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Lens.Framework.UI;

[AddComponentMenu("LUI/LRarity", 20)]
public class LRarity : UIBehaviour
{
	[SerializeField]
	private Sprite m_BackgroundImage;

	public RectTransform m_Background;

	public RectTransform m_Highlight;

	[SerializeField]
	private Sprite[] m_HighlightImage;

	[SerializeField]
	private int m_Total;

	[SerializeField]
	private int m_Current;

	[SerializeField]
	public Sprite backgroundImage
	{
		get
		{
			return m_BackgroundImage;
		}
		set
		{
			if (!(m_BackgroundImage == value))
			{
				UpdateSprite(m_Background.transform, value);
			}
		}
	}

	public RectTransform background
	{
		get
		{
			return m_Background;
		}
		set
		{
			m_Background = value;
		}
	}

	public RectTransform highlight
	{
		get
		{
			return m_Highlight;
		}
		set
		{
			m_Highlight = value;
		}
	}

	[SerializeField]
	public Sprite[] highlightImage
	{
		get
		{
			return m_HighlightImage;
		}
		set
		{
			if (m_HighlightImage != value)
			{
				UpdateSprite(m_Highlight.transform, value);
			}
		}
	}

	public int total
	{
		get
		{
			return m_Total;
		}
		set
		{
			if (m_Total != value)
			{
				m_Total = Mathf.Clamp(value, 0, (highlightImage == null) ? value : highlightImage.Length);
				UpdateDisplay();
			}
		}
	}

	public int current
	{
		get
		{
			return m_Current;
		}
		set
		{
			if (!Mathf.Approximately(m_Current, value))
			{
				m_Current = Mathf.Clamp(value, 0, m_Total);
				UpdateCurrent();
			}
		}
	}

	private void UpdateSprite(Transform container, params Sprite[] sprite)
	{
		for (int i = 0; i < container.childCount; i++)
		{
			container.GetChild(i).GetComponent<Image>().sprite = sprite[i];
		}
	}

	private void UpdateCurrent()
	{
		Transform transform = m_Highlight.transform;
		for (int i = 0; i < transform.childCount; i++)
		{
			Image component = transform.GetChild(i).GetComponent<Image>();
			if (i == current)
			{
				component.enabled = true;
			}
			else
			{
				component.enabled = false;
			}
		}
	}

	private void UpdateDisplay()
	{
		if (!(m_Background == null) && !(m_Highlight == null))
		{
			UpdateStar(m_Background, m_BackgroundImage);
			UpdateStar(m_Highlight, m_HighlightImage);
			UpdateCurrent();
		}
	}

	private void UpdateStar(Transform container, params Sprite[] sprites)
	{
		if (sprites != null)
		{
			while (sprites.Length < container.childCount)
			{
				container.GetChild(0).SetParent(null);
			}
			if (sprites.Length > container.childCount)
			{
				Sprite sprite = sprites[container.childCount];
				Image component = new GameObject("Img", typeof(Image)).GetComponent<Image>();
				component.transform.SetParent(container, worldPositionStays: false);
				component.sprite = sprite;
			}
		}
	}
}
