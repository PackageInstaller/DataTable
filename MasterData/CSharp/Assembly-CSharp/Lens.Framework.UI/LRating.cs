using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Lens.Framework.UI;

[AddComponentMenu("LUI/LRating", 11)]
public class LRating : UIBehaviour
{
	[SerializeField]
	private Sprite m_BackgroundImage;

	[SerializeField]
	private Sprite m_HighlightImage;

	[SerializeField]
	private HorizontalOrVerticalLayoutGroup m_Background;

	[SerializeField]
	private HorizontalOrVerticalLayoutGroup m_Highlight;

	[SerializeField]
	private float m_Spacing;

	[SerializeField]
	private int m_Total;

	[SerializeField]
	private float m_Current;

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
				UpdateSprite(value, m_Background.transform);
			}
		}
	}

	[SerializeField]
	public Sprite highlightImage
	{
		get
		{
			return m_HighlightImage;
		}
		set
		{
			if (!(m_HighlightImage == value))
			{
				UpdateSprite(value, m_Highlight.transform);
			}
		}
	}

	public HorizontalOrVerticalLayoutGroup background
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

	public HorizontalOrVerticalLayoutGroup highlight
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

	public float spacing
	{
		get
		{
			if (m_Background != null)
			{
				return m_Background.spacing;
			}
			if (m_Highlight != null)
			{
				return m_Highlight.spacing;
			}
			return m_Spacing;
		}
		set
		{
			if (m_Background != null)
			{
				m_Background.spacing = value;
			}
			if (m_Highlight != null)
			{
				m_Highlight.spacing = value;
			}
			m_Spacing = value;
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
				m_Total = Mathf.Max(0, value);
				UpdateDisplay();
			}
		}
	}

	public float current
	{
		get
		{
			return m_Current;
		}
		set
		{
			if (!Mathf.Approximately(m_Current, value))
			{
				m_Current = Mathf.Clamp(value, 0f, total);
				UpdateCurrent();
			}
		}
	}

	protected override void Awake()
	{
		UpdateSpacing();
		UpdateDisplay();
	}

	private void UpdateStar(Sprite sprite, Transform container)
	{
		while (total < container.childCount)
		{
			container.GetChild(0).SetParent(null);
		}
		while (total > container.childCount)
		{
			Image component = new GameObject("Star", typeof(Image)).GetComponent<Image>();
			component.transform.SetParent(container, worldPositionStays: false);
			component.fillMethod = Image.FillMethod.Horizontal;
			component.type = Image.Type.Filled;
			component.sprite = sprite;
			component.gameObject.hideFlags = HideFlags.HideAndDontSave;
		}
	}

	private void UpdateDisplay()
	{
		if (!(m_Background == null) && !(m_Highlight == null))
		{
			UpdateStar(m_BackgroundImage, m_Background.transform);
			UpdateStar(m_BackgroundImage, m_Highlight.transform);
			UpdateCurrent();
		}
	}

	private void UpdateCurrent()
	{
		Transform transform = m_Highlight.transform;
		for (int i = 0; i < transform.childCount; i++)
		{
			Image component = transform.GetChild(i).GetComponent<Image>();
			int num = i + 1;
			if ((float)num < current)
			{
				component.fillAmount = 1f;
				component.enabled = true;
			}
			else if ((float)num - current < 1f)
			{
				component.type = Image.Type.Filled;
				if (background is HorizontalLayoutGroup)
				{
					component.fillMethod = Image.FillMethod.Horizontal;
					component.fillOrigin = 0;
				}
				else
				{
					component.fillMethod = Image.FillMethod.Vertical;
					component.fillOrigin = 1;
				}
				component.fillAmount = 1f + current - (float)num;
				component.enabled = true;
			}
			else
			{
				component.enabled = false;
			}
		}
	}

	private void UpdateSprite(Sprite sprite, Transform container)
	{
		for (int i = 0; i < container.childCount; i++)
		{
			Image component = container.GetChild(i).GetComponent<Image>();
			component.sprite = sprite;
			component.SetNativeSize();
		}
	}

	private void UpdateSpacing()
	{
		if (m_Background != null)
		{
			m_Background.spacing = m_Spacing;
		}
		if (m_Highlight != null)
		{
			m_Highlight.spacing = m_Spacing;
		}
	}
}
