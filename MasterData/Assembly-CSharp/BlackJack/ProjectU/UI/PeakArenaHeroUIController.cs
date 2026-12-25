using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PeakArenaHeroUIController : UIControllerBase
{
	public Action<int> EventOnHeroClick;

	private PeakArenaHeroUIData m_data;

	private PeakArenaHeroData m_heroData;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rootBtn;

	[AutoBind("./LevelBGGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_qualityStateCtrl;

	[AutoBind("./LevelBGGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroImg;

	[AutoBind("./LevelGroup/LevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelTxt;

	[AutoBind("./PropertyDummy", AutoBindAttribute.InitState.NotInit, true)]
	public Transform m_propertyDummy;

	[AutoBind("./SpareTag", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_spareTag;

	[AutoBind("./BattleFormationImage", AutoBindAttribute.InitState.NotInit, true)]
	public Image m_battleAssistImage;

	public PeakArenaHeroUIData Data => m_data;

	public PeakArenaHeroData HeroData => m_heroData;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_rootBtn", OnHeroClick);
	}

	public void RefreshHero(PeakArenaHeroUIData p1)
	{
		m_data = p1;
		m_heroData = null;
		if (p1 == null)
		{
			Debug.LogError("HeroUIData = null");
			return;
		}
		m_heroData = p1.heroData;
		if (m_heroData == null)
		{
			Debug.LogError("HeroData = null");
			return;
		}
		SetHeroInfo(m_heroData.charInfo);
		SetLevelActive(p1.isUIShowVocation);
		SetVocationActive(p1.isUIShowVocation);
		SetSpareTagActive(m_heroData.isSpare);
		SetBattleAssistActive();
		if (p1.isUIShowBanned)
		{
			m_rootStateCtrl.SetToUIStateExtra("Banned", p2: true, p3: false);
		}
		else if (p1.isUIShowPicked)
		{
			m_rootStateCtrl.SetToUIStateExtra("OnBoard", p2: true, p3: false);
		}
		else if (p1.isUIShowPickSelect)
		{
			m_rootStateCtrl.SetToUIStateExtra("Selected", p2: false, p3: false);
		}
		else if (p1.isUIShowBanSelect)
		{
			m_rootStateCtrl.SetToUIStateExtra("RedBanned", p2: false, p3: false);
		}
		else
		{
			m_rootStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
		}
	}

	public void RefreshBan(PeakArenaHeroData p1)
	{
		m_heroData = p1;
		if (p1 != null)
		{
			SetHeroInfo(p1.charInfo);
			SetLevelActive(p1: false);
			SetVocationActive(p1: false);
			SetSpareTagActive(p1.isSpare);
			m_rootStateCtrl.SetToUIStateExtra("Show", p2: false, p3: false);
		}
		else
		{
			SetLevelActive(p1: false);
			SetVocationActive(p1: false);
			SetRarity(Rarity.Rarity_N, 0);
			SetSpareTagActive(p1: false);
			m_rootStateCtrl.SetToUIStateExtra("Empty", p2: true, p3: false);
		}
		SetBattleAssistActive();
	}

	public void RefreshPick(PeakArenaHeroData p1, bool p2, bool p3)
	{
		m_heroData = p1;
		if (p2)
		{
			SetLevelActive(p1: false);
			SetVocationActive(p1: false);
			SetRarity(Rarity.Rarity_N, 0);
			SetSpareTagActive(p1: false);
			m_rootStateCtrl.SetToUIStateExtra("ShinnyEmpty", p2: false, p3: false);
		}
		else if (p1 != null)
		{
			SetHeroInfo(p1.charInfo);
			SetLevelActive(p3);
			SetVocationActive(p1: true);
			SetSpareTagActive(p1.isSpare);
			m_rootStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
		}
		else
		{
			SetLevelActive(p1: false);
			SetVocationActive(p1: false);
			SetRarity(Rarity.Rarity_N, 0);
			SetSpareTagActive(p1: false);
			m_rootStateCtrl.SetToUIStateExtra("Empty", p2: true, p3: false);
		}
		SetBattleAssistActive();
	}

	public void RefreshSpare(PeakArenaHeroUIData p1)
	{
		m_data = p1;
		m_heroData = p1?.heroData;
		if (m_heroData != null)
		{
			SetHeroInfo(m_heroData.charInfo);
			SetLevelActive(p1.isUIShowVocation);
			SetVocationActive(p1.isUIShowVocation);
			SetSpareTagActive(m_heroData.isSpare);
			m_rootStateCtrl.SetToUIStateExtra(p1.isUIShowPickSelect ? "Selected" : "Normal", p2: true, p3: false);
		}
		else
		{
			SetLevelActive(p1: false);
			SetVocationActive(p1: false);
			SetRarity(Rarity.Rarity_N, 0);
			SetSpareTagActive(p1: false);
			m_rootStateCtrl.SetToUIStateExtra("Empty", p2: true, p3: false);
		}
		SetBattleAssistActive();
	}

	public void RefreshAdjust(PeakArenaHeroData p1)
	{
		m_heroData = p1;
		if (p1 != null)
		{
			SetHeroInfo(p1.charInfo);
			SetLevelActive(p1: false);
			SetVocationActive(p1: false);
			SetSpareTagActive(p1.isSpare);
			m_rootStateCtrl.SetActiveSafely(p2: true);
			m_rootStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
		}
		else
		{
			m_rootStateCtrl.SetActiveSafely(p2: false);
		}
		SetBattleAssistActive();
	}

	public void PlayPickShow()
	{
		m_rootStateCtrl.SetToUIStateExtra("Show");
	}

	private void SetHeroInfo(StaticActor p1)
	{
		if (p1 != null)
		{
			SetRarity(p1._0024aGC(), p1._0024IJC());
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1._0024IJC());
			if (configDataCharacterInfo != null)
			{
				m_heroImg.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterCircleHeadIconPath(configDataCharacterInfo.CharacterShowId));
				m_levelTxt.text = p1._0024WgC().ToString();
				ConfigDataLoader.Instance.GetConfigDataCareerInfo((int)configDataCharacterInfo.Career);
				ActorSignCareerCtrl.SetInfo(p1, m_propertyDummy);
			}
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
				ActorSignCareerCtrl.SetInfo(p1, m_propertyDummy);
			}
		}
	}

	private void SetLevelActive(bool p1)
	{
		m_levelTxt.transform.parent.SetActiveSafely(p1);
	}

	private void SetVocationActive(bool p1)
	{
		m_propertyDummy.SetActiveSafely(p1);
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
		if (m_heroData == null || m_heroData.battleAssistId == 0)
		{
			m_battleAssistImage.SetActiveSafely(p2: false);
			return;
		}
		ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(m_heroData.battleAssistId);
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

	private void OnHeroClick(UIControllerBase p1)
	{
		if (EventOnHeroClick != null && m_heroData != null)
		{
			EventOnHeroClick(m_heroData.heroId);
		}
	}
}
