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

	public void SetCollapse(bool _1)
	{
		_ = m_bIsLock;
	}

	public void Show(ConfigDataUnrealSeaInfo _1, bool _1 = false, bool _1 = false, bool _1 = false, bool _1 = false, bool _1 = false, bool _1 = false)
	{
		m_imgGrey.SetSpriteSafely(AssetUtility.GetAsset<Sprite>(_1.ImageBefore));
		m_imgLight.SetSpriteSafely(AssetUtility.GetAsset<Sprite>(_1.Image));
		if (_1)
		{
			m_uiState.SetToUIStateExtra("Grey", true);
		}
		else if (_1)
		{
			m_uiState.SetToUIStateExtra("Normal", true);
		}
		else
		{
			m_uiState.SetToUIStateExtra("Alpha", true);
		}
		m_Cfg = _1;
		m_bIsLock = _1;
		if (!m_bIsLock && !_1)
		{
			m_goRedMark.SetActiveSafely(_1 && !_1);
		}
		else
		{
			m_goRedMark.SetActiveSafely(_1: false);
		}
		m_txtNum.text = ConfigDataUtils._0024MGb(_1.NameStrKey);
	}

	public void PlayShowState(float _1)
	{
		m_uiState.SetActiveSafely(_1: false);
		StopAllCoroutines();
		StartCoroutine(DelayPlayState(_1));
	}

	private IEnumerator DelayPlayState(float _1)
	{
		if (_1 > 0f)
		{
			yield return new WaitForSecondsRealtime(_1);
		}
		m_uiState.SetActiveSafely(_1: true);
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
