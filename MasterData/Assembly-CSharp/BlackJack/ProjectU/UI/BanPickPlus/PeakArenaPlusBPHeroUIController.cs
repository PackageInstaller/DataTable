using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI.BanPickPlus;

public class PeakArenaPlusBPHeroUIController : UIControllerBase
{
	private bool m_canSelect;

	public Action<PeakArenaHeroUIData> ActionOnHeroClick;

	public Action<PeakArenaHeroUIData, Vector3> ActionOnHeroLongClicked;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_selectBtn;

	[AutoBind("./LevelBGGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_qualityStateCtrl;

	[AutoBind("./LevelBGGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroImg;

	[AutoBind("./LevelGroup/LevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelTxt;

	[AutoBind("./PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propertyDummy;

	[AutoBind("./SpareTag", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_spareTag;

	[AutoBind("./BattleFormationImage", AutoBindAttribute.InitState.NotInit, true)]
	public Image m_battleAssistImage;

	[AutoBind("./MeOrEnemey/Me", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_myHero;

	[AutoBind("./MeOrEnemey/Enemey", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_enemyHero;

	public PeakArenaHeroUIData HeroUIData { get; protected set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_selectBtn.AddClickListener(OnSelectBtnClick);
		SetButtonLongPressEndListener("m_selectBtn", OnLongClicked);
	}

	public void UpdateHeroInfo(PeakArenaHeroUIData _1, bool _1)
	{
		m_canSelect = _1;
		HeroUIData = _1;
		SetHeroInfo(HeroUIData.heroData.charInfo);
		UpdateHeroState(_1);
		SetSpareTagActive(HeroUIData.heroData.isSpare);
		SetBattleAssistActive();
		m_myHero.SetActiveSafely(_1.heroData.MyOrEnemy <= 0);
		m_enemyHero.SetActiveSafely(_1.heroData.MyOrEnemy >= 0);
	}

	public void UpdateHeroState(PeakArenaHeroUIData _1)
	{
		if (_1.isUIShowBanned)
		{
			m_mainState.SetToUIStateExtra("Banned", true, false);
		}
		else if (_1.isUIShowPicked)
		{
			m_mainState.SetToUIStateExtra("OnBoard", true, false);
		}
		else if (_1.isUIShowPickSelect)
		{
			m_mainState.SetToUIStateExtra("Selected", false, false);
		}
		else if (_1.isUIShowBanSelect)
		{
			m_mainState.SetToUIStateExtra("RedBanned", false, false);
		}
		else if (_1.heroData.MyOrEnemy == 2)
		{
			m_mainState.SetToUIStateExtra("HaventGot", true, false);
		}
		else
		{
			m_mainState.SetToUIStateExtra("Normal", true, false);
		}
	}

	private void SetHeroInfo(CharInstanceInfo _1)
	{
		if (_1 != null)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1.m_charId);
			if (configDataCharacterInfo != null)
			{
				SetRarity(configDataCharacterInfo.GetRarity(_1.m_star), _1.m_charId);
				m_heroImg.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterCircleHeadIconPath(configDataCharacterInfo.CharacterShowId));
				m_levelTxt.text = _1.m_level.ToString();
			}
			ActorSignCareerCtrl.SetInfo(_1, m_propertyDummy.transform);
		}
	}

	private void SetSpareTagActive(bool _1)
	{
		m_spareTag.SetActiveSafely(_1);
	}

	private void SetBattleAssistActive()
	{
		if (m_battleAssistImage == null)
		{
			return;
		}
		if (HeroUIData == null || HeroUIData.heroData == null || HeroUIData.heroData.battleAssistId == 0)
		{
			m_battleAssistImage.SetActiveSafely(_1: false);
			return;
		}
		ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(HeroUIData.heroData.battleAssistId);
		if (configDataBattleAssistInfo != null)
		{
			m_battleAssistImage.sprite = AssetUtility.GetSprite(configDataBattleAssistInfo.Icon);
			m_battleAssistImage.SetActiveSafely(_1: true);
		}
	}

	private void SetRarity(Rarity _1, int _1)
	{
		switch (_1)
		{
		case Rarity.Rarity_N:
			m_qualityStateCtrl.SetToUIStateExtra("N", true, false);
			break;
		case Rarity.Rarity_R:
			m_qualityStateCtrl.SetToUIStateExtra("R", true, false);
			break;
		case Rarity.Rarity_SR:
			m_qualityStateCtrl.SetToUIStateExtra("SR", true, false);
			break;
		case Rarity.Rarity_SSR:
			m_qualityStateCtrl.SetToUIStateExtra(CharacterUtil.IsURLCollectionChr(_1) ? "LLR" : "SSR", true, false);
			break;
		default:
			m_qualityStateCtrl.SetToUIStateExtra("N", true, false);
			break;
		}
	}

	private void OnSelectBtnClick()
	{
		if (m_canSelect && ActionOnHeroClick != null)
		{
			ActionOnHeroClick(HeroUIData);
		}
	}

	private void OnLongClicked(UIControllerBase _1)
	{
		if (ActionOnHeroLongClicked != null)
		{
			ActionOnHeroLongClicked(HeroUIData, transform.position);
		}
	}
}
