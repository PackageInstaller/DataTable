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

	public void Show(ConfigDataUnrealSeaInfo _1, int _1, bool _1, bool _1, bool _1, bool _1)
	{
		UnrealSeaCfg = _1;
		SetTitles(_1);
		SetMoonState(_1);
		SetStampState(_1);
		SetMainState(_1, _1);
	}

	private void SetTitles(ConfigDataUnrealSeaInfo _1)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		if (_1 != null)
		{
			text2 = ConfigDataUtils._0024kGb(_1.NameStrKey);
			ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(_1.BattleSectionId);
			if (configDataUnrealSeaBattleSectionInfo != null)
			{
				text = ConfigDataUtils._0024kGb(configDataUnrealSeaBattleSectionInfo.NameStrKey);
			}
		}
		m_txtTitle.text = text;
		m_txtSubTitle.text = text2;
	}

	private void SetMoonState(int _1)
	{
		string text = Mathf.Clamp(_1 + 1, 1, 8).ToString();
		m_moonStateCtrl.SetToUIStateExtra(text, true);
	}

	private void SetStampState(ConfigDataUnrealSeaInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		ConfigDataZhongQiuUIComplement configDataZhongQiuUIComplement = ConfigDataLoader.Instance.GetConfigDataZhongQiuUIComplement(_1.ID);
		if (configDataZhongQiuUIComplement != null)
		{
			Sprite sprite = AssetUtility.GetSprite(configDataZhongQiuUIComplement.StampIcon);
			if (sprite != null)
			{
				m_imgStamp.SetSpriteSafely(sprite);
			}
		}
	}

	private void SetMainState(bool _1, bool _1)
	{
		if (_1)
		{
			m_uiState.SetToUIStateExtra("Grey", true);
		}
		else if (_1)
		{
			m_uiState.SetToUIStateExtra("Compeleted", true);
		}
		else
		{
			m_uiState.SetToUIStateExtra("Normal", true);
		}
	}

	private void OnDisable()
	{
		StopAllCoroutines();
	}

	private void OnClick(UIControllerBase _1)
	{
		if (OnSelect != null)
		{
			OnSelect(UnrealSeaCfg);
		}
	}
}
