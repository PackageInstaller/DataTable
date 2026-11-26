using Azur.Gameplay.UI;
using Lens.Framework.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class CellRealTimePetCatchBonus : UIModule
{
	private const string BIND_TXT_NAME = "txt_LowHp";

	private const string BIND_ICON_UP_01 = "active_icon_up_01";

	private const string BIND_ICON_UP_02 = "active_icon_up_02";

	private const string BIND_ICON_UP_03 = "active_icon_up_03";

	private const string BIND_ICON_DOWN_01 = "active_icon_down_01";

	private const string BIND_ICON_DOWN_02 = "active_icon_down_02";

	private const string Glow = "glow";

	private TextMeshProUGUI m_txtName;

	private GameObject m_iconUp01;

	private GameObject m_iconUp02;

	private GameObject m_iconUp03;

	private GameObject m_iconDown01;

	private GameObject m_iconDown02;

	private LImage m_glow;

	private GameObject m_bonusContent;

	private Transform m_offset;

	private RectTransform m_progressRoot;

	private Transform m_progressOriginalParent;

	private LayoutElement m_layoutElement;

	private Vector2 m_defaultSize;

	private float m_defaultPreferredHeight;

	private Animation m_animation;

	private Color m_GlowRedColor = new Color(244f / 255f, 127f / 255f, 114f / 255f, 1f);

	private Color m_GlowGreenColor = new Color(173f / 255f, 244f / 255f, 94f / 255f, 1f);

	public int Index { get; private set; } = -1;

	public override void BindComponent()
	{
		m_txtName = bind.GetComponent<TextMeshProUGUI>("txt_LowHp");
		m_iconUp01 = bind.Get<GameObject>("active_icon_up_01");
		m_iconUp02 = bind.Get<GameObject>("active_icon_up_02");
		m_iconUp03 = bind.Get<GameObject>("active_icon_up_03");
		m_iconDown01 = bind.Get<GameObject>("active_icon_down_01");
		m_iconDown02 = bind.Get<GameObject>("active_icon_down_02");
		GameObject gameObject = bind.Get<GameObject>("glow");
		m_glow = ((gameObject != null) ? gameObject.GetComponent<LImage>() : null);
		_ = m_glow == null;
		m_offset = base.gameObject.transform.Find("offset");
		m_bonusContent = m_offset?.Find("animRoot")?.gameObject;
		m_layoutElement = base.gameObject.GetComponent<LayoutElement>();
		RectTransform rectTransform = base.gameObject.transform as RectTransform;
		m_defaultSize = ((rectTransform != null) ? rectTransform.sizeDelta : Vector2.zero);
		m_defaultPreferredHeight = ((m_layoutElement != null) ? m_layoutElement.preferredHeight : (-1f));
		m_animation = base.gameObject.GetComponent<Animation>();
		if (m_animation != null)
		{
			m_animation.playAutomatically = false;
		}
	}

	public override void Created()
	{
	}

	public void SetProgressItem(RectTransform progressRoot)
	{
		Index = -1;
		if (m_bonusContent != null)
		{
			m_bonusContent.SetActive(value: false);
		}
		if (m_animation != null)
		{
			m_animation.Stop();
		}
		m_progressRoot = progressRoot;
		if (progressRoot != null)
		{
			if (m_progressOriginalParent == null)
			{
				m_progressOriginalParent = progressRoot.parent;
			}
			Transform transform = ((m_offset != null) ? m_offset : gameObject.transform);
			progressRoot.SetParent(transform, worldPositionStays: false);
			progressRoot.anchorMin = new Vector2(0.5f, 0.5f);
			progressRoot.anchorMax = new Vector2(0.5f, 0.5f);
			progressRoot.SetAsLastSibling();
			if (m_layoutElement != null)
			{
				m_layoutElement.preferredHeight = progressRoot.sizeDelta.y;
			}
		}
	}

	public void SetBonusItem()
	{
		if (m_progressRoot != null)
		{
			m_progressRoot.SetParent(m_progressOriginalParent, worldPositionStays: false);
			m_progressRoot = null;
		}
		if (m_bonusContent != null)
		{
			m_bonusContent.SetActive(value: true);
		}
		if (m_layoutElement != null)
		{
			m_layoutElement.preferredHeight = m_defaultPreferredHeight;
		}
		RectTransform rectTransform = gameObject.transform as RectTransform;
		if (rectTransform != null)
		{
			rectTransform.sizeDelta = m_defaultSize;
		}
	}

	public void PlayInAnim()
	{
		if (m_animation != null)
		{
			m_animation.Rewind();
			m_animation.Play();
		}
	}

	public void SetData(int index, string name, float value, ModuleRealTimePetCatchBonusHud.EBonusArrowType arrowType)
	{
		Index = index;
		if (m_txtName != null)
		{
			m_txtName.text = name;
		}
		RefreshArrowState(arrowType);
	}

	private void RefreshArrowState(ModuleRealTimePetCatchBonusHud.EBonusArrowType arrowType)
	{
		HideAllIcons();
		bool flag = false;
		GameObject gameObject = null;
		switch (arrowType)
		{
		case ModuleRealTimePetCatchBonusHud.EBonusArrowType.Up1:
			gameObject = m_iconUp01;
			flag = true;
			break;
		case ModuleRealTimePetCatchBonusHud.EBonusArrowType.Up2:
			gameObject = m_iconUp02;
			flag = true;
			break;
		case ModuleRealTimePetCatchBonusHud.EBonusArrowType.Up3:
			gameObject = m_iconUp03;
			flag = true;
			break;
		case ModuleRealTimePetCatchBonusHud.EBonusArrowType.Down1:
			gameObject = m_iconDown01;
			break;
		case ModuleRealTimePetCatchBonusHud.EBonusArrowType.Down2:
			gameObject = m_iconDown02;
			break;
		}
		if (gameObject != null)
		{
			gameObject.SetActive(value: true);
		}
		if (m_glow != null)
		{
			m_glow.color = (flag ? m_GlowGreenColor : m_GlowRedColor);
		}
	}

	private void HideAllIcons()
	{
		if (m_iconUp01 != null)
		{
			m_iconUp01.SetActive(value: false);
		}
		if (m_iconUp02 != null)
		{
			m_iconUp02.SetActive(value: false);
		}
		if (m_iconUp03 != null)
		{
			m_iconUp03.SetActive(value: false);
		}
		if (m_iconDown01 != null)
		{
			m_iconDown01.SetActive(value: false);
		}
		if (m_iconDown02 != null)
		{
			m_iconDown02.SetActive(value: false);
		}
	}

	private string FormatValue(float value)
	{
		float num = Mathf.Abs(value);
		if (num >= 1f)
		{
			return string.Format("{0}{1:F1}%", (value >= 0f) ? "+" : "", value);
		}
		if (num > 0f)
		{
			return string.Format("{0}{1:F2}%", (value >= 0f) ? "+" : "", value);
		}
		return "+0%";
	}
}
