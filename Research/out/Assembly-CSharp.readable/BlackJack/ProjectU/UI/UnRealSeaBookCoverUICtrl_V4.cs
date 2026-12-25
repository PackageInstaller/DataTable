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

public sealed class UnRealSeaBookCoverUICtrl_V4 : UIControllerBase
{
	public ConfigDataUnrealSeaInfo m_Cfg;

	public Action<ConfigDataUnrealSeaInfo> onSelect;

	private bool m_bIsLock;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiState;

	[AutoBind("./Openstate", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiShowState;

	[AutoBind("./MoonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_moonStateCtrl;

	[AutoBind("./BarGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_barGroupStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnClick;

	[AutoBind("./Fx", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_gofxRoot;

	[AutoBind("./ImageLight", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgLight;

	[AutoBind("./ImageMiddle", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgMiddle;

	[AutoBind("./TextGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameTxt;

	[AutoBind("./TextGroup/NameText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameTxt1;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btnClick.onClick.AddListener(OnClick);
	}

	public void Show(ConfigDataUnrealSeaInfo p1, int p2, bool p3 = false, bool p4 = false, bool p5 = false, bool p6 = false)
	{
		m_Cfg = p1;
		m_bIsLock = p3;
		if (p1 != null)
		{
			m_imgMiddle.SetSpriteSafely(AssetUtility.GetAsset<Sprite>(p1.Image));
			m_nameTxt1.text = p1.Name;
			ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(p1.BattleSectionId);
			if (configDataUnrealSeaBattleSectionInfo != null)
			{
				m_nameTxt.text = ConfigDataUtils._0024Shb(configDataUnrealSeaBattleSectionInfo.NameStrKey);
			}
		}
		switch (p2)
		{
		default:
			m_moonStateCtrl.SetToUIStateExtra("1", p2: true);
			break;
		case 1:
			m_moonStateCtrl.SetToUIStateExtra("2", p2: true);
			break;
		case 2:
			m_moonStateCtrl.SetToUIStateExtra("3", p2: true);
			break;
		case 3:
			m_moonStateCtrl.SetToUIStateExtra("4", p2: true);
			break;
		case 4:
			m_moonStateCtrl.SetToUIStateExtra("5", p2: true);
			break;
		case 5:
			m_moonStateCtrl.SetToUIStateExtra("6", p2: true);
			break;
		case 6:
			m_moonStateCtrl.SetToUIStateExtra("7", p2: true);
			break;
		case 7:
			m_moonStateCtrl.SetToUIStateExtra("8", p2: true);
			break;
		}
		if (p2 <= 1)
		{
			m_barGroupStateCtrl.SetToUIStateExtra("Group12", p2: true);
		}
		else if (p2 <= 5)
		{
			m_barGroupStateCtrl.SetToUIStateExtra("Group3456", p2: true);
		}
		else
		{
			m_barGroupStateCtrl.SetToUIStateExtra("Group78", p2: true);
		}
		if (p3)
		{
			m_uiState.SetToUIStateExtra("Grey", p2: true);
		}
		else if (p4)
		{
			m_uiState.SetToUIStateExtra("Alpha", p2: true);
		}
		else
		{
			m_uiState.SetToUIStateExtra("Normal", p2: true);
		}
	}

	public void PlayShowState(float p1)
	{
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
