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

	public void UpdateHeroState(PeakArenaHeroData _1, bool _1, bool _1)
	{
		SetHeroInfo(_1.charInfo);
		SetLevelActive(_1);
		SetVocationActive(_1);
	}

	private void SetHeroInfo(CharInstanceInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1.m_charId);
		if (configDataCharacterInfo != null)
		{
			SetRarity(configDataCharacterInfo.GetRarity(_1.m_star), _1.m_charId);
			m_heroImg.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterCircleHeadIconPath(configDataCharacterInfo.CharacterShowId));
			m_levelTxt.text = _1.m_level.ToString();
			ConfigDataCareerInfo configDataCareerInfo = ConfigDataLoader.Instance.GetConfigDataCareerInfo((int)configDataCharacterInfo.Career);
			m_jobIcon.sprite = ((configDataCareerInfo != null) ? AssetUtility.GetSprite(configDataCareerInfo.BattleIconPath) : null);
			m_propertyIcon.sprite = AssetUtility.GetSprite(CommonUtility.GetPropertyPath(configDataCharacterInfo.ActorSign, configDataCharacterInfo.ID));
			ColorWeaknessComp component = m_propertyIcon.GetComponent<ColorWeaknessComp>();
			if (component != null)
			{
				component.ChangeSprite();
			}
			string text = configDataCharacterInfo.ActorSign.ToString().Substring("ActorSign_".Length);
			m_bGState.SetToUIStateExtra(text);
		}
	}

	private void SetLevelActive(bool _1)
	{
		m_levelTxt.transform.parent.SetActiveSafely(_1);
	}

	private void SetVocationActive(bool _1)
	{
		m_propertyIcon.transform.parent.SetActiveSafely(_1);
		m_jobIcon.transform.parent.SetActiveSafely(_1);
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

	private void OnHeroClick()
	{
		if (ActionOnHeroClick != null)
		{
			ActionOnHeroClick(m_heroData);
		}
	}
}
