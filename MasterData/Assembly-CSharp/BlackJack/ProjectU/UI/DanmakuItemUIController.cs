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

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> _1)
	{
		ScrollItemCtrl.EventOnUIItemNeedFill = _1;
	}

	public void UpdateDanmakuItemInfo(int _1, string _1, int _1)
	{
		ResetContentText();
		m_background.SetActiveSafely(_1 % 2 != 0);
		m_turnText.text = _1.ToString();
		m_contentText.text = _1;
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_contentText.rectTransform);
	}

	public void PlayTextTweenPos()
	{
		if (!(m_contentText == null) && !(m_contentMaskRectTransform == null) && m_contentText.rectTransform.rect.width > m_contentMaskRectTransform.rect.width)
		{
			m_contentTextTweenPos.from = Vector3.zero;
			m_contentTextTweenPos.to = new Vector3(m_contentMaskRectTransform.rect.width - m_contentText.rectTransform.rect.width - 20f, 0f, 0f);
			SetToUIStateExtra(_1: true);
		}
	}

	private void SetToUIStateExtra(bool _1)
	{
		if (_1 && !(m_contentText == null) && !(m_contentMaskRectTransform == null))
		{
			if (m_contentText.rectTransform.rect.width <= m_contentMaskRectTransform.rect.width)
			{
				ResetContentText();
			}
			else
			{
				m_contentUIState.SetToUIStateExtra("Play", _1: false, _1: true, SetToUIStateExtra);
			}
		}
	}

	private void ResetContentText()
	{
		m_contentUIState.StopStateChanging(true, true);
		m_contentText.rectTransform.anchoredPosition = Vector2.zero;
		m_contentTextTweenPos.from = Vector3.zero;
		m_contentTextTweenPos.to = Vector3.zero;
	}
}
