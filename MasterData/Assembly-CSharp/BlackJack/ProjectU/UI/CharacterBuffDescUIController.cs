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

	public UIProcess CreateTip1State(bool _1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void ShowInfo(GameObject _1, int _1)
	{
		ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(_1);
		m_descText.text = ConfigDataUtils._0024kGb(configDataActorBufInfo.BuffDescStrKey);
		m_titleText.text = ConfigDataUtils._0024kGb(configDataActorBufInfo.NameDescStrKey);
		m_tipBg.SetActiveSafely(_1: false);
		m_panelState.SetToUIStateExtra("Show");
		StartCoroutine(WaitShow(_1));
	}

	public void ShowInfo(GameObject _1, string _1, string _1)
	{
		m_descText.text = _1;
		m_titleText.text = _1;
		m_tipBg.SetActiveSafely(_1: false);
		m_panelState.SetToUIStateExtra("Show");
		StartCoroutine(WaitShow(_1));
	}

	private IEnumerator WaitShow(GameObject _1)
	{
		yield return null;
		m_tipBg.SetActiveSafely(_1: true);
		UpdatePanelPos(_1, m_tipBg.GetComponent<RectTransform>());
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_blackBGButton.onClick.AddListener(OnBackCb);
	}

	private void UpdatePanelPos(GameObject _1, RectTransform _1)
	{
		Vector3 position = _1.transform.position;
		_1.transform.position = position;
		RectTransform rectTransform = _1.transform as RectTransform;
		float num = _1.GetComponent<RectTransform>().rect.height * 0.5f;
		float x = 0f;
		float num2 = 0f;
		RectTransform rectTransform2 = _1.transform.parent.transform as RectTransform;
		int num3 = 960;
		if (rectTransform2 != null)
		{
			num3 = (int)rectTransform2.rect.width / 2;
		}
		if (rectTransform.anchoredPosition.x < 0f && rectTransform.anchoredPosition.x - _1.rect.width * 0.5f < (float)(-num3))
		{
			x = (float)(-num3) - (rectTransform.anchoredPosition.x - _1.rect.width * 0.5f);
		}
		else if (rectTransform.anchoredPosition.x > 0f && rectTransform.anchoredPosition.x + _1.rect.width * 0.5f > (float)num3)
		{
			x = (float)num3 - (rectTransform.anchoredPosition.x + _1.rect.width * 0.5f);
		}
		num2 = ((!(position.y > 0f)) ? (_1.rect.height * 0.4f + num) : (0f - num - _1.rect.height * 0.4f));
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
