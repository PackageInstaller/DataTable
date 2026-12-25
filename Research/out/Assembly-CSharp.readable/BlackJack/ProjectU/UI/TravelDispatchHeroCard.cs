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
		m_txtProgress.SetActiveSafely(p2: false);
		m_txtProgress.SetTextSafely(string.Empty);
		m_wishLabel.SetActiveSafely(p2: false);
		SetCardState(CardState.Unselect, p2: false);
	}

	public void SetActive(bool p1)
	{
		gameObject.SetActiveSafely(p1);
		if (!p1)
		{
			m_imgHead.sprite = null;
		}
	}

	public void Inflate(TravelHomeBuilding p1, int p2, int p3)
	{
		CharId = p2;
		ContextCity = p3;
		string text = ConfigDataUtils._0024Shb(ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p2).NameStrKey);
		HomeTravelCharacterInfo characterInfo = p1.GetCharacterInfo(p2);
		if (characterInfo == null)
		{
			Debug.LogError($"HomeTravelCharacterInfo not exist charId {p2} {text}!");
		}
		m_txtName.text = text;
		m_txtName2.text = text;
		UIUtility.SetHeadIcon(m_imgHead, p2);
		ConfigDataHomeTravelCharacterInfo configDataHomeTravelCharacterInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataHomeTravelCharacterInfo(p2);
		TravelUIUtility.SetHeroTags(m_heroTagsRoot, configDataHomeTravelCharacterInfo?.Tags);
		m_txtLv.SetTextSafely(characterInfo?.Level ?? 1);
		if (characterInfo == null)
		{
			m_imgProgress.SetFillAmountSafely(0f);
		}
		else
		{
			if (p1.IsCharacterLevelMax(p2))
			{
				m_imgProgress.SetFillAmountSafely(1f);
			}
			else
			{
				int p4 = ConfigDataLoader.Instance.GetConfigDataHomeTravelCharacterLevelInfo(characterInfo.Level)?.NextLevelNeedExp ?? 0;
				SetExpSlider(characterInfo.Exp, p4);
			}
			if (TravelUIUtility.IsEnableShowCharExp)
			{
				ConfigDataHomeTravelCharacterLevelInfo configDataHomeTravelCharacterLevelInfo = ConfigDataLoader.Instance.GetConfigDataHomeTravelCharacterLevelInfo(characterInfo.Level);
				string text2 = ((configDataHomeTravelCharacterLevelInfo != null) ? configDataHomeTravelCharacterLevelInfo.NextLevelNeedExp.ToString() : "--");
				m_txtProgress.SetActiveSafely(p2: true);
				m_txtProgress.SetTextSafely(characterInfo.Exp + "/" + text2);
			}
			else
			{
				m_txtProgress.SetActiveSafely(p2: false);
				m_txtProgress.SetTextSafely(string.Empty);
			}
		}
		RefreshWishLable(p1);
	}

	public void RefreshWishLable(TravelHomeBuilding p1)
	{
		bool p2 = TravelUIUtility.HasCharWishLable(CharId, ContextCity, p1);
		m_wishLabel.SetActiveSafely(p2);
	}

	public void SetCardClickListener(Action<UIControllerBase> p1)
	{
		SetButtonClickListener("m_btnCard", p1);
	}

	public void SetExpSlider(int p1, int p2)
	{
		m_imgProgress.SetFillAmountSafely(((float)p2 > 0f) ? (1f * (float)p1 / (float)p2) : 1f);
	}

	public void ToggleSelect()
	{
		if (SelectedState == CardState.Select)
		{
			SetCardState(CardState.Unselect, p2: true);
		}
		else if (SelectedState == CardState.Unselect)
		{
			SetCardState(CardState.Select, p2: true);
		}
	}

	public void SetCardState(CardState p1, bool p2)
	{
		if (SelectedState != p1)
		{
			SelectedState = p1;
			m_stateCtrl.SetToUIStateExtra(SelectedState.ToString(), !p2);
		}
	}
}
