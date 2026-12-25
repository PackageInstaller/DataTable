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

	public void UpdateHeroInfo(PeakArenaHeroUIData p1, bool p2)
	{
		m_canSelect = p2;
		HeroUIData = p1;
		SetHeroInfo(HeroUIData.heroData.charInfo);
		UpdateHeroState(p1);
		SetSpareTagActive(HeroUIData.heroData.isSpare);
		SetBattleAssistActive();
		m_myHero.SetActiveSafely(p1.heroData.MyOrEnemy <= 0);
		m_enemyHero.SetActiveSafely(p1.heroData.MyOrEnemy >= 0);
	}

	public void UpdateHeroState(PeakArenaHeroUIData p1)
	{
		if (p1.isUIShowBanned)
		{
			m_mainState.SetToUIStateExtra("Banned", p2: true, p3: false);
		}
		else if (p1.isUIShowPicked)
		{
			m_mainState.SetToUIStateExtra("OnBoard", p2: true, p3: false);
		}
		else if (p1.isUIShowPickSelect)
		{
			m_mainState.SetToUIStateExtra("Selected", p2: false, p3: false);
		}
		else if (p1.isUIShowBanSelect)
		{
			m_mainState.SetToUIStateExtra("RedBanned", p2: false, p3: false);
		}
		else if (p1.heroData.MyOrEnemy == 2)
		{
			m_mainState.SetToUIStateExtra("HaventGot", p2: true, p3: false);
		}
		else
		{
			m_mainState.SetToUIStateExtra("Normal", p2: true, p3: false);
		}
	}

	private void SetHeroInfo(CharInstanceInfo p1)
	{
		if (p1 != null)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1.m_charId);
			if (configDataCharacterInfo != null)
			{
				SetRarity(configDataCharacterInfo.GetRarity(p1.m_star), p1.m_charId);
				m_heroImg.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterCircleHeadIconPath(configDataCharacterInfo.CharacterShowId));
				m_levelTxt.text = p1.m_level.ToString();
			}
			ActorSignCareerCtrl.SetInfo(p1, m_propertyDummy.transform);
		}
	}

	private void SetSpareTagActive(bool p1)
	{
		m_spareTag.SetActiveSafely(p1);
	}

	private void SetBattleAssistActive()
	{
		if (m_battleAssistImage == null)
		{
			return;
		}
		if (HeroUIData == null || HeroUIData.heroData == null || HeroUIData.heroData.battleAssistId == 0)
		{
			m_battleAssistImage.SetActiveSafely(p2: false);
			return;
		}
		ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(HeroUIData.heroData.battleAssistId);
		if (configDataBattleAssistInfo != null)
		{
			m_battleAssistImage.sprite = AssetUtility.GetSprite(configDataBattleAssistInfo.Icon);
			m_battleAssistImage.SetActiveSafely(p2: true);
		}
	}

	private void SetRarity(Rarity p1, int p2)
	{
		switch (p1)
		{
		case Rarity.Rarity_N:
			m_qualityStateCtrl.SetToUIStateExtra("N", p2: true, p3: false);
			break;
		case Rarity.Rarity_R:
			m_qualityStateCtrl.SetToUIStateExtra("R", p2: true, p3: false);
			break;
		case Rarity.Rarity_SR:
			m_qualityStateCtrl.SetToUIStateExtra("SR", p2: true, p3: false);
			break;
		case Rarity.Rarity_SSR:
			m_qualityStateCtrl.SetToUIStateExtra(CharacterUtil.IsURLCollectionChr(p2) ? "LLR" : "SSR", p2: true, p3: false);
			break;
		default:
			m_qualityStateCtrl.SetToUIStateExtra("N", p2: true, p3: false);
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

	private void OnLongClicked(UIControllerBase p1)
	{
		if (ActionOnHeroLongClicked != null)
		{
			ActionOnHeroLongClicked(HeroUIData, transform.position);
		}
	}
}
