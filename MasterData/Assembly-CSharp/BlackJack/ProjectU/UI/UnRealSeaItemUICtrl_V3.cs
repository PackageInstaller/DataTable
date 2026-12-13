using System;
using System.Collections;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class UnRealSeaItemUICtrl_V3 : UIControllerBase
{
	public ConfigDataUnrealSeaInfo m_Cfg;

	public Action<ConfigDataUnrealSeaInfo> onSelect;

	private bool m_bIsLock;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiState;

	[AutoBind("./Openstate", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiShowState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnClick;

	[AutoBind("./ImageLight", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgLight;

	[AutoBind("./ImageMiddle", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgGrey;

	[AutoBind("./Fx", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_gofxRoot;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btnClick.onClick.AddListener(OnClick);
	}

	public void SetCollapse(bool _1)
	{
		_ = m_bIsLock;
	}

	public void Show(ConfigDataUnrealSeaInfo _1, int _1, bool _1 = false, bool _1 = false, bool _1 = false, bool _1 = false)
	{
		m_imgLight.SetSpriteSafely(AssetUtility.GetAsset<Sprite>(_1.ImageBefore));
		m_imgGrey.SetSpriteSafely(AssetUtility.GetAsset<Sprite>(_1.Image));
		if (_1)
		{
			m_uiState.SetToUIStateExtra("Grey", true);
		}
		else if (!_1)
		{
			m_uiState.SetToUIStateExtra("Normal", true);
		}
		else
		{
			m_uiState.SetToUIStateExtra("Alpha", true);
		}
		m_Cfg = _1;
		m_bIsLock = _1;
		if (m_gofxRoot.childCount > 0)
		{
			int num = _1 % m_gofxRoot.childCount;
			for (int i = 0; i < m_gofxRoot.childCount; i++)
			{
				m_gofxRoot.GetChild(i).SetActiveSafely(i == num);
			}
		}
	}

	public void PlayShowState(float _1)
	{
		m_uiShowState.SetToUIStateExtra("Open");
		m_uiShowState.SetActiveSafely(_1: false);
		StopAllCoroutines();
		StartCoroutine(DelayPlayState(_1));
	}

	private IEnumerator DelayPlayState(float _1)
	{
		if (_1 > 0f)
		{
			yield return new WaitForSecondsRealtime(_1);
		}
		m_uiShowState.SetToUIStateExtra("Open");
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
