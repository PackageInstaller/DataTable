using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BadgeDescUIController : UIControllerBase
{
	private Vector3 m_defaultPos;

	private float x_offset = 0.4f;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_blackBGButton;

	[AutoBind("./Detail/BGImages/Image", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_image;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_detail;

	[AutoBind("./Detail/DescScorllViewList/ViewPort/Content/DescText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_descText;

	[AutoBind("./Detail/BigTitleText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_bigTitleText;

	[AutoBind("./Detail/DateTextGroup/DateText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_dateText;

	[AutoBind("./Detail/DescriptionText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_sourceText;

	[AutoBind("./Detail/BadgeDummy", AutoBindAttribute.InitState.NotInit, false)]
	private RectTransform m_badgeDummy;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_defaultPos = m_detail.gameObject.transform.position;
	}

	public void ResetController()
	{
		m_detail.gameObject.transform.position = m_defaultPos;
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void UpdateView(ConfigDataBadgeInfo p1, DateTime p2)
	{
		if (p1 != null)
		{
			UIUtility.SetPlayerBadge(m_badgeDummy, p1.ID);
			m_bigTitleText.text = ConfigDataUtils._0024Shb(p1.NameStrKey);
			m_descText.text = ConfigDataUtils._0024Shb(p1.DescStrKey);
			m_sourceText.text = ConfigDataUtils._0024Shb(p1.SourceStrKey);
			if (p2 != DateTime.MinValue)
			{
				m_dateText.SetActiveSafely(p2: true);
				m_dateText.text = UIUtility.DateTimeToString(p2);
			}
			else
			{
				m_dateText.SetActiveSafely(p2: false);
			}
		}
	}

	public void UpdatePanelPos(GameObject p1, int p2)
	{
		if (p1 == null)
		{
			return;
		}
		Vector3 position = p1.transform.position;
		m_detail.transform.position = position;
		RectTransform rectTransform = m_detail.transform as RectTransform;
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_detail.transform as RectTransform);
		if (rectTransform == null)
		{
			return;
		}
		if (p2 == 0)
		{
			float num = p1.GetComponent<RectTransform>().rect.height * 0.5f;
			float x = 0f;
			float num2 = 0f;
			RectTransform rectTransform2 = m_detail.transform.parent.transform as RectTransform;
			float num3 = 960f;
			float num4 = 1080f;
			if (rectTransform2 != null)
			{
				num3 = rectTransform2.rect.width / 2f;
				num4 = rectTransform2.rect.height;
			}
			if (rectTransform.anchoredPosition.x < 0f && rectTransform.anchoredPosition.x - GetBgTramsform().rect.width * 0.5f < 0f - num3)
			{
				x = 0f - num3 - (rectTransform.anchoredPosition.x - GetBgTramsform().rect.width * 0.5f);
			}
			else if (rectTransform.anchoredPosition.x > 0f && rectTransform.anchoredPosition.x + GetBgTramsform().rect.width * 0.5f > num3)
			{
				x = num3 - (rectTransform.anchoredPosition.x + GetBgTramsform().rect.width * 0.5f);
			}
			float num5 = num4 / 2f;
			if (position.y > 0f)
			{
				num2 = 0f - num - GetBgTramsform().rect.height * x_offset;
				if ((double)(0f - rectTransform.anchoredPosition.y - num2) + (double)GetBgTramsform().rect.height * 0.5 > (double)num5)
				{
					num2 = GetBgTramsform().rect.height / 2f - num5 - rectTransform.anchoredPosition.y;
				}
			}
			else
			{
				num2 = GetBgTramsform().rect.height * x_offset + num;
				if ((double)(rectTransform.anchoredPosition.y + num2) + (double)GetBgTramsform().rect.height * 0.5 > (double)num5)
				{
					num2 = num5 - rectTransform.anchoredPosition.y - GetBgTramsform().rect.height / 2f;
				}
			}
			rectTransform.anchoredPosition += new Vector2(x, num2);
		}
		else
		{
			float num6 = p1.GetComponent<RectTransform>().rect.height * 0.5f;
			float num7 = 290f + num6;
			if (position.x > 0.5f)
			{
				num7 = 0f - num7;
			}
			float y = 0f;
			if (rectTransform.anchoredPosition.y < 0f && rectTransform.anchoredPosition.y - GetBgTramsform().rect.height * 0.5f < -500f)
			{
				y = -500f - (rectTransform.anchoredPosition.y - GetBgTramsform().rect.height * 0.5f);
			}
			else if (rectTransform.anchoredPosition.y > 0f && rectTransform.anchoredPosition.y + GetBgTramsform().rect.height * 0.5f > 500f)
			{
				y = 500f - (rectTransform.anchoredPosition.y + GetBgTramsform().rect.height * 0.5f);
			}
			rectTransform.anchoredPosition = rectTransform.anchoredPosition + new Vector2(num7, 0f) + new Vector2(0f, y);
		}
	}

	private RectTransform GetBgTramsform()
	{
		return m_image.transform as RectTransform;
	}
}
