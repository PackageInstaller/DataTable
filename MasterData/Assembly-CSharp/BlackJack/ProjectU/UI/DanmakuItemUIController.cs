using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DanmakuItemUIController : UIControllerBase
{
	[AutoBind("./Image", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_background;

	[AutoBind("./Turn", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_turnText;

	[AutoBind("./Content", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_contentUIState;

	[AutoBind("./Content", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_contentMaskRectTransform;

	[AutoBind("./Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public TweenPos2 m_contentTextTweenPos;

	[AutoBind("./Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_contentText;

	public ScrollItemBaseUIController ScrollItemCtrl { get; private set; }

	public void Init()
	{
		ScrollItemCtrl = gameObject.GetComponent<ScrollItemBaseUIController>();
		ScrollItemCtrl.Init(this);
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> p1)
	{
		ScrollItemCtrl.EventOnUIItemNeedFill = p1;
	}

	public void UpdateDanmakuItemInfo(int p1, string p2, int p3)
	{
		ResetContentText();
		m_background.SetActiveSafely(p1 % 2 != 0);
		m_turnText.text = p3.ToString();
		m_contentText.text = p2;
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_contentText.rectTransform);
	}

	public void PlayTextTweenPos()
	{
		if (!(m_contentText == null) && !(m_contentMaskRectTransform == null) && m_contentText.rectTransform.rect.width > m_contentMaskRectTransform.rect.width)
		{
			m_contentTextTweenPos.from = Vector3.zero;
			m_contentTextTweenPos.to = new Vector3(m_contentMaskRectTransform.rect.width - m_contentText.rectTransform.rect.width - 20f, 0f, 0f);
			SetToUIStateExtra(p1: true);
		}
	}

	private void SetToUIStateExtra(bool p1)
	{
		if (p1 && !(m_contentText == null) && !(m_contentMaskRectTransform == null))
		{
			if (m_contentText.rectTransform.rect.width <= m_contentMaskRectTransform.rect.width)
			{
				ResetContentText();
			}
			else
			{
				m_contentUIState.SetToUIStateExtra("Play", p2: false, p3: true, SetToUIStateExtra);
			}
		}
	}

	private void ResetContentText()
	{
		m_contentUIState.StopStateChanging(p1: true);
		m_contentText.rectTransform.anchoredPosition = Vector2.zero;
		m_contentTextTweenPos.from = Vector3.zero;
		m_contentTextTweenPos.to = Vector3.zero;
	}
}
