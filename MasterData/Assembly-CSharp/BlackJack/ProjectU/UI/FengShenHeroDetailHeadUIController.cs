using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FengShenHeroDetailHeadUIController : UIControllerBase
{
	public CharacterShowInfo ShowInfo;

	public Action<CharacterShowInfo> EventOnHeroClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_rootBtn;

	[AutoBind("./CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroImg;

	[AutoBind("./RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroRarityImg;

	[AutoBind("./LevelGroup/LevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelTxt;

	[AutoBind("./HeroCategoryGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_propertyIcon;

	[AutoBind("./HeroCategoryGroup/LLRJobEffect", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_llrJobEffect;

	[AutoBind("./HeroVocationGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_jobIcon;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (null != m_rootBtn)
		{
			m_rootBtn.onClick.AddListener(OnHeroClick);
		}
	}

	public void SetHeroInfo(CharacterShowInfo _1)
	{
		ShowInfo = _1;
		if (null != m_rootStateCtrl)
		{
			m_rootStateCtrl.SetToUIStateExtra((_1 != null) ? "Normal" : "Empty");
		}
		if (_1 == null)
		{
			return;
		}
		ConfigDataCharacterInfo confInfo = _1.m_confInfo;
		if (confInfo != null)
		{
			UIUtility.SetSmallHeadIcon(m_heroImg, m_heroRarityImg, confInfo.ID, false);
			m_levelTxt.text = _1.m_info._0024bFC().ToString();
			ConfigDataCareerInfo configDataCareerInfo = ConfigDataLoader.Instance.GetConfigDataCareerInfo((int)confInfo.Career);
			m_jobIcon.sprite = ((configDataCareerInfo != null) ? AssetUtility.GetSprite(configDataCareerInfo.BattleIconPath) : null);
			m_propertyIcon.sprite = AssetUtility.GetSprite(CommonUtility.GetPropertyPath(confInfo.ActorSign, confInfo.ID));
			m_llrJobEffect.SetActiveSafely(CharacterUtil.IsURLCollectionChr(confInfo.ID));
			ColorWeaknessComp component = m_propertyIcon.GetComponent<ColorWeaknessComp>();
			if (component != null)
			{
				component.ChangeSprite();
			}
		}
	}

	public void SelectHeroInfo(CharacterShowInfo _1)
	{
		if (null != m_rootStateCtrl && gameObject.activeSelf)
		{
			CommonUIStateController rootStateCtrl = m_rootStateCtrl;
			string text;
			if (ShowInfo == _1)
			{
				text = "Select";
			}
			else
			{
				text = ((ShowInfo == null) ? "Empty" : "Normal");
			}
			rootStateCtrl.SetToUIStateExtra(text);
		}
	}

	private void OnHeroClick()
	{
		if (EventOnHeroClick != null)
		{
			EventOnHeroClick(ShowInfo);
		}
	}
}
