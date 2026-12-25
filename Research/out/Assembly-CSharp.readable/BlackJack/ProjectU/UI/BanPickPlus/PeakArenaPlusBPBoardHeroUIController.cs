using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI.BanPickPlus;

public class PeakArenaPlusBPBoardHeroUIController : UIControllerBase
{
	private PeakArenaHeroData m_heroData;

	public Action<PeakArenaHeroData> ActionOnHeroClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_heroBtn;

	[AutoBind("./LevelBGGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_qualityStateCtrl;

	[AutoBind("./Root/Mask/HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroImg;

	[AutoBind("./Root/FirstHandPanel/LeftHeroGroup/Hero1/Root/LevelGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelTxt;

	[AutoBind("./Root/FirstHandPanel/LeftHeroGroup/Hero1/Root/PropertyGroup/JobImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_propertyIcon;

	[AutoBind("./Root/FirstHandPanel/LeftHeroGroup/Hero1/Root/PropertyGroup/JobImage/GuardImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_jobIcon;

	[AutoBind("./PropertyBG", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_bGState;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_heroBtn.AddClickListener(OnHeroClick);
	}

	public void UpdateHeroState(PeakArenaHeroData p1, bool p2, bool p3)
	{
		SetHeroInfo(p1.charInfo);
		SetLevelActive(p2);
		SetVocationActive(p2);
	}

	private void SetHeroInfo(CharInstanceInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1.m_charId);
		if (configDataCharacterInfo != null)
		{
			SetRarity(configDataCharacterInfo.GetRarity(p1.m_star), p1.m_charId);
			m_heroImg.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterCircleHeadIconPath(configDataCharacterInfo.CharacterShowId));
			m_levelTxt.text = p1.m_level.ToString();
			ConfigDataCareerInfo configDataCareerInfo = ConfigDataLoader.Instance.GetConfigDataCareerInfo((int)configDataCharacterInfo.Career);
			m_jobIcon.sprite = ((configDataCareerInfo != null) ? AssetUtility.GetSprite(configDataCareerInfo.BattleIconPath) : null);
			m_propertyIcon.sprite = AssetUtility.GetSprite(CommonUtility.GetPropertyPath(configDataCharacterInfo.ActorSign, configDataCharacterInfo.ID));
			ColorWeaknessComp component = m_propertyIcon.GetComponent<ColorWeaknessComp>();
			if (component != null)
			{
				component.ChangeSprite();
			}
			string p2 = configDataCharacterInfo.ActorSign.ToString().Substring("ActorSign_".Length);
			m_bGState.SetToUIStateExtra(p2);
		}
	}

	private void SetLevelActive(bool p1)
	{
		m_levelTxt.transform.parent.SetActiveSafely(p1);
	}

	private void SetVocationActive(bool p1)
	{
		m_propertyIcon.transform.parent.SetActiveSafely(p1);
		m_jobIcon.transform.parent.SetActiveSafely(p1);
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

	private void OnHeroClick()
	{
		if (ActionOnHeroClick != null)
		{
			ActionOnHeroClick(m_heroData);
		}
	}
}
