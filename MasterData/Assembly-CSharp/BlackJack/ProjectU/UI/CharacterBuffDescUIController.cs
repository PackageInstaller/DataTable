using System;
using System.Collections;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterBuffDescUIController : UIControllerBase
{
	[AutoBind("./Root", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_tipBg;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_blackBGButton;

	[AutoBind("./Root/DescGroup/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./Root/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	public event Action EventOnBackButtonClick;

	public UIProcess CreateTip1State(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void ShowInfo(GameObject p1, int p2)
	{
		ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(p2);
		m_descText.text = ConfigDataUtils._0024Shb(configDataActorBufInfo.BuffDescStrKey);
		m_titleText.text = ConfigDataUtils._0024Shb(configDataActorBufInfo.NameDescStrKey);
		m_tipBg.SetActiveSafely(p2: false);
		m_panelState.SetToUIStateExtra("Show");
		StartCoroutine(WaitShow(p1));
	}

	public void ShowInfo(GameObject p1, string p2, string p3)
	{
		m_descText.text = p3;
		m_titleText.text = p2;
		m_tipBg.SetActiveSafely(p2: false);
		m_panelState.SetToUIStateExtra("Show");
		StartCoroutine(WaitShow(p1));
	}

	private IEnumerator WaitShow(GameObject p1)
	{
		yield return null;
		m_tipBg.SetActiveSafely(p2: true);
		UpdatePanelPos(p1, m_tipBg.GetComponent<RectTransform>());
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_blackBGButton.onClick.AddListener(OnBackCb);
	}

	private void UpdatePanelPos(GameObject p1, RectTransform p2)
	{
		Vector3 position = p1.transform.position;
		p2.transform.position = position;
		RectTransform rectTransform = p2.transform as RectTransform;
		float num = p1.GetComponent<RectTransform>().rect.height * 0.5f;
		float x = 0f;
		float num2 = 0f;
		RectTransform rectTransform2 = p2.transform.parent.transform as RectTransform;
		int num3 = 960;
		if (rectTransform2 != null)
		{
			num3 = (int)rectTransform2.rect.width / 2;
		}
		if (rectTransform.anchoredPosition.x < 0f && rectTransform.anchoredPosition.x - p2.rect.width * 0.5f < (float)(-num3))
		{
			x = (float)(-num3) - (rectTransform.anchoredPosition.x - p2.rect.width * 0.5f);
		}
		else if (rectTransform.anchoredPosition.x > 0f && rectTransform.anchoredPosition.x + p2.rect.width * 0.5f > (float)num3)
		{
			x = (float)num3 - (rectTransform.anchoredPosition.x + p2.rect.width * 0.5f);
		}
		num2 = ((!(position.y > 0f)) ? (p2.rect.height * 0.4f + num) : (0f - num - p2.rect.height * 0.4f));
		rectTransform.anchoredPosition += new Vector2(x, num2);
		LayoutRebuilder.ForceRebuildLayoutImmediate(gameObject.transform as RectTransform);
	}

	private void OnBackCb()
	{
		if (EventOnBackButtonClick != null)
		{
			EventOnBackButtonClick();
		}
	}
}
