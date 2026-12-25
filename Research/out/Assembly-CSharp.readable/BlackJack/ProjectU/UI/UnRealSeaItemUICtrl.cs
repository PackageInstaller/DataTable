using System;
using System.Collections;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class UnRealSeaItemUICtrl : UIControllerBase
{
	public ConfigDataUnrealSeaInfo m_Cfg;

	public Action<ConfigDataUnrealSeaInfo> onSelect;

	private bool m_bIsLock;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiShowState;

	[AutoBind("./ChapterButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiState;

	[AutoBind("./ChapterButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goRedMark;

	[AutoBind("./ChapterButton/LightImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgLight;

	[AutoBind("./ChapterButton/GreyImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgGrey;

	[AutoBind("./ChapterButton/GreyImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtNum;

	[AutoBind("./ChapterButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btnClick.onClick.AddListener(OnClick);
	}

	public void SetCollapse(bool p1)
	{
		_ = m_bIsLock;
	}

	public void Show(ConfigDataUnrealSeaInfo p1, bool p2 = false, bool p3 = false, bool p4 = false, bool p5 = false, bool p6 = false, bool p7 = false)
	{
		m_imgGrey.SetSpriteSafely(AssetUtility.GetAsset<Sprite>(p1.ImageBefore));
		m_imgLight.SetSpriteSafely(AssetUtility.GetAsset<Sprite>(p1.Image));
		if (p2)
		{
			m_uiState.SetToUIStateExtra("Grey", p2: true);
		}
		else if (p3)
		{
			m_uiState.SetToUIStateExtra("Normal", p2: true);
		}
		else
		{
			m_uiState.SetToUIStateExtra("Alpha", p2: true);
		}
		m_Cfg = p1;
		m_bIsLock = p2;
		if (!m_bIsLock && !p7)
		{
			m_goRedMark.SetActiveSafely(p5 && !p6);
		}
		else
		{
			m_goRedMark.SetActiveSafely(p2: false);
		}
		m_txtNum.text = ConfigDataUtils._0024Shb(p1.NameStrKey);
	}

	public void PlayShowState(float p1)
	{
		m_uiState.SetActiveSafely(p2: false);
		StopAllCoroutines();
		StartCoroutine(DelayPlayState(p1));
	}

	private IEnumerator DelayPlayState(float p1)
	{
		if (p1 > 0f)
		{
			yield return new WaitForSecondsRealtime(p1);
		}
		m_uiState.SetActiveSafely(p2: true);
		m_uiShowState.SetToUIStateExtra("Show");
	}

	private void OnDisable()
	{
		StopAllCoroutines();
	}

	private void OnClick()
	{
		if (onSelect != null)
		{
			onSelect(m_Cfg);
		}
	}
}
