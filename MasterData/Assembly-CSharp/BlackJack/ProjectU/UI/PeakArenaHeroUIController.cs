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

	public void RefreshHero(PeakArenaHeroUIData _1)
	{
		m_data = _1;
		m_heroData = null;
		if (_1 == null)
		{
			Debug.LogError("HeroUIData = null");
			return;
		}
		m_heroData = _1.heroData;
		if (m_heroData == null)
		{
			Debug.LogError("HeroData = null");
			return;
		}
		SetHeroInfo(m_heroData.charInfo);
		SetLevelActive(_1.isUIShowVocation);
		SetVocationActive(_1.isUIShowVocation);
		SetSpareTagActive(m_heroData.isSpare);
		SetBattleAssistActive();
		if (_1.isUIShowBanned)
		{
			m_rootStateCtrl.SetToUIStateExtra("Banned", true, false);
		}
		else if (_1.isUIShowPicked)
		{
			m_rootStateCtrl.SetToUIStateExtra("OnBoard", true, false);
		}
		else if (_1.isUIShowPickSelect)
		{
			m_rootStateCtrl.SetToUIStateExtra("Selected", false, false);
		}
		else if (_1.isUIShowBanSelect)
		{
			m_rootStateCtrl.SetToUIStateExtra("RedBanned", false, false);
		}
		else
		{
			m_rootStateCtrl.SetToUIStateExtra("Normal", true, false);
		}
	}

	public void RefreshBan(PeakArenaHeroData _1)
	{
		m_heroData = _1;
		if (_1 != null)
		{
			SetHeroInfo(_1.charInfo);
			SetLevelActive(_1: false);
			SetVocationActive(_1: false);
			SetSpareTagActive(_1.isSpare);
			m_rootStateCtrl.SetToUIStateExtra("Show", false, false);
		}
		else
		{
			SetLevelActive(_1: false);
			SetVocationActive(_1: false);
			SetRarity(Rarity.Rarity_N, 0);
			SetSpareTagActive(_1: false);
			m_rootStateCtrl.SetToUIStateExtra("Empty", true, false);
		}
		SetBattleAssistActive();
	}

	public void RefreshPick(PeakArenaHeroData _1, bool _1, bool _1)
	{
		m_heroData = _1;
		if (_1)
		{
			SetLevelActive(_1: false);
			SetVocationActive(_1: false);
			SetRarity(Rarity.Rarity_N, 0);
			SetSpareTagActive(_1: false);
			m_rootStateCtrl.SetToUIStateExtra("ShinnyEmpty", false, false);
		}
		else if (_1 != null)
		{
			SetHeroInfo(_1.charInfo);
			SetLevelActive(_1);
			SetVocationActive(_1: true);
			SetSpareTagActive(_1.isSpare);
			m_rootStateCtrl.SetToUIStateExtra("Normal", true, false);
		}
		else
		{
			SetLevelActive(_1: false);
			SetVocationActive(_1: false);
			SetRarity(Rarity.Rarity_N, 0);
			SetSpareTagActive(_1: false);
			m_rootStateCtrl.SetToUIStateExtra("Empty", true, false);
		}
		SetBattleAssistActive();
	}

	public void RefreshSpare(PeakArenaHeroUIData _1)
	{
		m_data = _1;
		m_heroData = _1?.heroData;
		if (m_heroData != null)
		{
			SetHeroInfo(m_heroData.charInfo);
			SetLevelActive(_1.isUIShowVocation);
			SetVocationActive(_1.isUIShowVocation);
			SetSpareTagActive(m_heroData.isSpare);
			m_rootStateCtrl.SetToUIStateExtra(_1.isUIShowPickSelect ? "Selected" : "Normal", true, false);
		}
		else
		{
			SetLevelActive(_1: false);
			SetVocationActive(_1: false);
			SetRarity(Rarity.Rarity_N, 0);
			SetSpareTagActive(_1: false);
			m_rootStateCtrl.SetToUIStateExtra("Empty", true, false);
		}
		SetBattleAssistActive();
	}

	public void RefreshAdjust(PeakArenaHeroData _1)
	{
		m_heroData = _1;
		if (_1 != null)
		{
			SetHeroInfo(_1.charInfo);
			SetLevelActive(_1: false);
			SetVocationActive(_1: false);
			SetSpareTagActive(_1.isSpare);
			m_rootStateCtrl.SetActiveSafely(_1: true);
			m_rootStateCtrl.SetToUIStateExtra("Normal", true, false);
		}
		else
		{
			m_rootStateCtrl.SetActiveSafely(_1: false);
		}
		SetBattleAssistActive();
	}

	public void PlayPickShow()
	{
		m_rootStateCtrl.SetToUIStateExtra("Show");
	}

	private void SetHeroInfo(StaticActor _1)
	{
		if (_1 != null)
		{
			SetRarity(_1._0024IbC(), _1._0024QeC());
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1._0024QeC());
			if (configDataCharacterInfo != null)
			{
				m_heroImg.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterCircleHeadIconPath(configDataCharacterInfo.CharacterShowId));
				m_levelTxt.text = _1._0024fbC().ToString();
				ConfigDataLoader.Instance.GetConfigDataCareerInfo((int)configDataCharacterInfo.Career);
				ActorSignCareerCtrl.SetInfo(_1, m_propertyDummy);
			}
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
				ActorSignCareerCtrl.SetInfo(_1, m_propertyDummy);
			}
		}
	}

	private void SetLevelActive(bool _1)
	{
		m_levelTxt.transform.parent.SetActiveSafely(_1);
	}

	private void SetVocationActive(bool _1)
	{
		m_propertyDummy.SetActiveSafely(_1);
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
		if (m_heroData == null || m_heroData.battleAssistId == 0)
		{
			m_battleAssistImage.SetActiveSafely(_1: false);
			return;
		}
		ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(m_heroData.battleAssistId);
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

	private void OnHeroClick(UIControllerBase _1)
	{
		if (EventOnHeroClick != null && m_heroData != null)
		{
			EventOnHeroClick(m_heroData.heroId);
		}
	}
}
