using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TravelDispatchHeroCard : UIControllerBase
{
	public enum CardState
	{
		None,
		Unselect,
		Select,
		Gray
	}

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnCard;

	[AutoBind("./ProgressGroup/ProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgProgress;

	[AutoBind("./ProgressGroup/TextLevel", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtLv;

	[AutoBind("./ProgressGroup/TextProgress", AutoBindAttribute.InitState.Inactive, false)]
	public Text m_txtProgress;

	[AutoBind("./HeroSpecialty", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_heroTagsRoot;

	[AutoBind("./HeroSpecialty/Specialty1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_heroTag1;

	[AutoBind("./HeroSpecialty/Specialty1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtHeroTag1;

	[AutoBind("./HeroSpecialty/Specialty2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_heroTag2;

	[AutoBind("./HeroSpecialty/Specialty2/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtHeroTag2;

	[AutoBind("./HeadIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgHead;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtName;

	[AutoBind("./Gray", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_grayArea;

	[AutoBind("./Gray/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtName2;

	[AutoBind("./WishLabel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_wishLabel;

	public CardState SelectedState { get; private set; }

	public int CharId { get; private set; }

	public int ContextCity { get; private set; }

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_txtProgress.SetActiveSafely(_1: false);
		m_txtProgress.SetTextSafely(string.Empty);
		m_wishLabel.SetActiveSafely(_1: false);
		SetCardState(CardState.Unselect, _1: false);
	}

	public void SetActive(bool _1)
	{
		gameObject.SetActiveSafely(_1);
		if (!_1)
		{
			m_imgHead.sprite = null;
		}
	}

	public void Inflate(TravelHomeBuilding _1, int _1, int _1)
	{
		CharId = _1;
		ContextCity = _1;
		string text = ConfigDataUtils._0024kGb(ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1).NameStrKey);
		HomeTravelCharacterInfo characterInfo = _1.GetCharacterInfo(_1);
		if (characterInfo == null)
		{
			Debug.LogError($"HomeTravelCharacterInfo not exist charId {_1} {text}!");
		}
		m_txtName.text = text;
		m_txtName2.text = text;
		UIUtility.SetHeadIcon(m_imgHead, _1);
		ConfigDataHomeTravelCharacterInfo configDataHomeTravelCharacterInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataHomeTravelCharacterInfo(_1);
		TravelUIUtility.SetHeroTags(m_heroTagsRoot, configDataHomeTravelCharacterInfo?.Tags);
		m_txtLv.SetTextSafely(characterInfo?.Level ?? 1);
		if (characterInfo == null)
		{
			m_imgProgress.SetFillAmountSafely(0f);
		}
		else
		{
			if (_1.IsCharacterLevelMax(_1))
			{
				m_imgProgress.SetFillAmountSafely(1f);
			}
			else
			{
				int num = ConfigDataLoader.Instance.GetConfigDataHomeTravelCharacterLevelInfo(characterInfo.Level)?.NextLevelNeedExp ?? 0;
				SetExpSlider(characterInfo.Exp, num);
			}
			if (TravelUIUtility.IsEnableShowCharExp)
			{
				ConfigDataHomeTravelCharacterLevelInfo configDataHomeTravelCharacterLevelInfo = ConfigDataLoader.Instance.GetConfigDataHomeTravelCharacterLevelInfo(characterInfo.Level);
				string text2 = ((configDataHomeTravelCharacterLevelInfo != null) ? configDataHomeTravelCharacterLevelInfo.NextLevelNeedExp.ToString() : "--");
				m_txtProgress.SetActiveSafely(_1: true);
				m_txtProgress.SetTextSafely(characterInfo.Exp + "/" + text2);
			}
			else
			{
				m_txtProgress.SetActiveSafely(_1: false);
				m_txtProgress.SetTextSafely(string.Empty);
			}
		}
		RefreshWishLable(_1);
	}

	public void RefreshWishLable(TravelHomeBuilding _1)
	{
		bool flag = TravelUIUtility.HasCharWishLable(CharId, ContextCity, _1);
		m_wishLabel.SetActiveSafely(flag);
	}

	public void SetCardClickListener(Action<UIControllerBase> _1)
	{
		SetButtonClickListener("m_btnCard", _1);
	}

	public void SetExpSlider(int _1, int _1)
	{
		m_imgProgress.SetFillAmountSafely(((float)_1 > 0f) ? (1f * (float)_1 / (float)_1) : 1f);
	}

	public void ToggleSelect()
	{
		if (SelectedState == CardState.Select)
		{
			SetCardState(CardState.Unselect, _1: true);
		}
		else if (SelectedState == CardState.Unselect)
		{
			SetCardState(CardState.Select, _1: true);
		}
	}

	public void SetCardState(CardState _1, bool _1)
	{
		if (SelectedState != _1)
		{
			SelectedState = _1;
			m_stateCtrl.SetToUIStateExtra(SelectedState.ToString(), !_1);
		}
	}
}
