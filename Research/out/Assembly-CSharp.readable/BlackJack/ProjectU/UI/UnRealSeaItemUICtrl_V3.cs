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

	public void SetCollapse(bool p1)
	{
		_ = m_bIsLock;
	}

	public void Show(ConfigDataUnrealSeaInfo p1, int p2, bool p3 = false, bool p4 = false, bool p5 = false, bool p6 = false)
	{
		m_imgLight.SetSpriteSafely(AssetUtility.GetAsset<Sprite>(p1.ImageBefore));
		m_imgGrey.SetSpriteSafely(AssetUtility.GetAsset<Sprite>(p1.Image));
		if (p3)
		{
			m_uiState.SetToUIStateExtra("Grey", p2: true);
		}
		else if (!p4)
		{
			m_uiState.SetToUIStateExtra("Normal", p2: true);
		}
		else
		{
			m_uiState.SetToUIStateExtra("Alpha", p2: true);
		}
		m_Cfg = p1;
		m_bIsLock = p3;
		if (m_gofxRoot.childCount > 0)
		{
			int num = p2 % m_gofxRoot.childCount;
			for (int i = 0; i < m_gofxRoot.childCount; i++)
			{
				m_gofxRoot.GetChild(i).SetActiveSafely(i == num);
			}
		}
	}

	public void PlayShowState(float p1)
	{
		m_uiShowState.SetToUIStateExtra("Open");
		m_uiShowState.SetActiveSafely(p2: false);
		StopAllCoroutines();
		StartCoroutine(DelayPlayState(p1));
	}

	private IEnumerator DelayPlayState(float p1)
	{
		if (p1 > 0f)
		{
			yield return new WaitForSecondsRealtime(p1);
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
