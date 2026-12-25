using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class UnRealSeaBookCoverUICtrl_ZhongQiuOB33 : UIControllerBase
{
	public ConfigDataUnrealSeaInfo UnrealSeaCfg;

	public Action<ConfigDataUnrealSeaInfo> OnSelect;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiState;

	[AutoBind("./Openstate", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiShowState;

	[AutoBind("./MoonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_moonStateCtrl;

	[AutoBind("./BarGroup/Stamp", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgStamp;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnClick;

	[AutoBind("./TextGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtTitle;

	[AutoBind("./TextGroup/NameText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtSubTitle;

	public ProjectUPlayerContext PlayerContext
	{
		get
		{
			if (GameManager.Instance == null)
			{
				return null;
			}
			return GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_btnClick", OnClick);
	}

	public void PlayFadeInAnim()
	{
		if ((bool)m_uiShowState)
		{
			m_uiShowState.SetToUIStateExtra("Open");
		}
	}

	public void Show(ConfigDataUnrealSeaInfo p1, int p2, bool p3, bool p4, bool p5, bool p6)
	{
		UnrealSeaCfg = p1;
		SetTitles(p1);
		SetMoonState(p2);
		SetStampState(p1);
		SetMainState(p3, p4);
	}

	private void SetTitles(ConfigDataUnrealSeaInfo p1)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		if (p1 != null)
		{
			text2 = ConfigDataUtils._0024Shb(p1.NameStrKey);
			ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(p1.BattleSectionId);
			if (configDataUnrealSeaBattleSectionInfo != null)
			{
				text = ConfigDataUtils._0024Shb(configDataUnrealSeaBattleSectionInfo.NameStrKey);
			}
		}
		m_txtTitle.text = text;
		m_txtSubTitle.text = text2;
	}

	private void SetMoonState(int p1)
	{
		string p2 = Mathf.Clamp(p1 + 1, 1, 8).ToString();
		m_moonStateCtrl.SetToUIStateExtra(p2, p2: true);
	}

	private void SetStampState(ConfigDataUnrealSeaInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		ConfigDataZhongQiuUIComplement configDataZhongQiuUIComplement = ConfigDataLoader.Instance.GetConfigDataZhongQiuUIComplement(p1.ID);
		if (configDataZhongQiuUIComplement != null)
		{
			Sprite sprite = AssetUtility.GetSprite(configDataZhongQiuUIComplement.StampIcon);
			if (sprite != null)
			{
				m_imgStamp.SetSpriteSafely(sprite);
			}
		}
	}

	private void SetMainState(bool p1, bool p2)
	{
		if (p1)
		{
			m_uiState.SetToUIStateExtra("Grey", p2: true);
		}
		else if (p2)
		{
			m_uiState.SetToUIStateExtra("Compeleted", p2: true);
		}
		else
		{
			m_uiState.SetToUIStateExtra("Normal", p2: true);
		}
	}

	private void OnDisable()
	{
		StopAllCoroutines();
	}

	private void OnClick(UIControllerBase p1)
	{
		if (OnSelect != null)
		{
			OnSelect(UnrealSeaCfg);
		}
	}
}
