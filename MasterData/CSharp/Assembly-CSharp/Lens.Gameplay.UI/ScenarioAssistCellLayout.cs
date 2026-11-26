using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

internal sealed class ScenarioAssistCellLayout
{
	private readonly VerticalLayoutGroup m_rootLayout;

	private readonly VerticalLayoutGroup m_contentLayout;

	private readonly LayoutElement m_contentElement;

	private readonly RectTransform m_attributes;

	private readonly VerticalLayoutGroup m_attributeLayout;

	private readonly LayoutElement m_attributeElement;

	private readonly LayoutElement m_buttons;

	private readonly LTextMeshProUGUI[] m_attributeTexts;

	public ScenarioAssistCellLayout(RectTransform root)
	{
		Transform transform = root.Find("content");
		m_rootLayout = root.GetComponent<VerticalLayoutGroup>();
		m_contentLayout = transform.GetComponent<VerticalLayoutGroup>();
		m_contentElement = transform.GetComponent<LayoutElement>();
		m_attributes = (RectTransform)transform.Find("attrVlg");
		m_attributeLayout = m_attributes.GetComponent<VerticalLayoutGroup>();
		m_attributeElement = m_attributes.GetComponent<LayoutElement>();
		m_buttons = transform.Find("btns").GetComponent<LayoutElement>();
		m_attributeTexts = new LTextMeshProUGUI[2]
		{
			m_attributes.Find("txt_attr_1").GetComponent<LTextMeshProUGUI>(),
			m_attributes.Find("txt_attr_2").GetComponent<LTextMeshProUGUI>()
		};
	}

	public float GetHeight()
	{
		float num = m_contentLayout.padding.vertical;
		bool activeSelf = m_attributes.gameObject.activeSelf;
		if (activeSelf)
		{
			float num2 = m_attributeLayout.padding.vertical;
			float availableWidth = Mathf.Max(0f, m_attributes.rect.width - (float)m_attributeLayout.padding.horizontal);
			int num3 = 0;
			LTextMeshProUGUI[] attributeTexts = m_attributeTexts;
			foreach (LTextMeshProUGUI lTextMeshProUGUI in attributeTexts)
			{
				if (lTextMeshProUGUI.gameObject.activeSelf)
				{
					if (num3++ > 0)
					{
						num2 += m_attributeLayout.spacing;
					}
					num2 += GetTextHeight(lTextMeshProUGUI, availableWidth);
				}
			}
			num += Mathf.Max(m_attributeElement.minHeight, num2);
		}
		if (m_buttons.gameObject.activeSelf)
		{
			if (activeSelf)
			{
				num += m_contentLayout.spacing;
			}
			num += Mathf.Max(m_buttons.minHeight, m_buttons.preferredHeight);
		}
		return (float)m_rootLayout.padding.vertical + Mathf.Max(m_contentElement.minHeight, num);
	}

	private static float GetTextHeight(LTextMeshProUGUI text, float availableWidth)
	{
		if (!text.enabled)
		{
			return 0f;
		}
		float num = Mathf.Max(0f, text.minWidth);
		float num2 = Mathf.Clamp(availableWidth, num, Mathf.Max(num, text.preferredWidth));
		RectTransform rectTransform = text.rectTransform;
		if (!Mathf.Approximately(rectTransform.rect.width, num2))
		{
			rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, num2);
		}
		return Mathf.Max(0f, Mathf.Max(text.minHeight, text.preferredHeight));
	}
}
