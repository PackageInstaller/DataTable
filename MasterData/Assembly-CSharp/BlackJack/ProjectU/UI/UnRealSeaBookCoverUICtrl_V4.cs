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

	public void Show(ConfigDataUnrealSeaInfo _1, int _1, bool _1 = false, bool _1 = false, bool _1 = false, bool _1 = false)
	{
		m_Cfg = _1;
		m_bIsLock = _1;
		if (_1 != null)
		{
			m_imgMiddle.SetSpriteSafely(AssetUtility.GetAsset<Sprite>(_1.Image));
			m_nameTxt1.text = _1.Name;
			ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(_1.BattleSectionId);
			if (configDataUnrealSeaBattleSectionInfo != null)
			{
				m_nameTxt.text = ConfigDataUtils._0024kGb(configDataUnrealSeaBattleSectionInfo.NameStrKey);
			}
		}
		switch (_1)
		{
		default:
			m_moonStateCtrl.SetToUIStateExtra("1", true);
			break;
		case 1:
			m_moonStateCtrl.SetToUIStateExtra("2", true);
			break;
		case 2:
			m_moonStateCtrl.SetToUIStateExtra("3", true);
			break;
		case 3:
			m_moonStateCtrl.SetToUIStateExtra("4", true);
			break;
		case 4:
			m_moonStateCtrl.SetToUIStateExtra("5", true);
			break;
		case 5:
			m_moonStateCtrl.SetToUIStateExtra("6", true);
			break;
		case 6:
			m_moonStateCtrl.SetToUIStateExtra("7", true);
			break;
		case 7:
			m_moonStateCtrl.SetToUIStateExtra("8", true);
			break;
		}
		if (_1 <= 1)
		{
			m_barGroupStateCtrl.SetToUIStateExtra("Group12", true);
		}
		else if (_1 <= 5)
		{
			m_barGroupStateCtrl.SetToUIStateExtra("Group3456", true);
		}
		else
		{
			m_barGroupStateCtrl.SetToUIStateExtra("Group78", true);
		}
		if (_1)
		{
			m_uiState.SetToUIStateExtra("Grey", true);
		}
		else if (_1)
		{
			m_uiState.SetToUIStateExtra("Alpha", true);
		}
		else
		{
			m_uiState.SetToUIStateExtra("Normal", true);
		}
	}

	public void PlayShowState(float _1)
	{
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
