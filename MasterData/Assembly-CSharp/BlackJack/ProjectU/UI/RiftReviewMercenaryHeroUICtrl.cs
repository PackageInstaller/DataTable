using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RiftReviewMercenaryHeroUICtrl : UIControllerBase
{
	[AutoBind("./HeadBgIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_headBgIcon;

	[AutoBind("./HeadIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_headIcon;

	[AutoBind("./LevelRoot/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propertyDummy;

	[AutoBind("./YongBing", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_yongBing;

	public void ShowItem(int _1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		Rarity rarity = configDataCharacterInfo.Rarity;
		m_headIcon.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterCircleHeadIconPath(configDataCharacterInfo.CharacterShowId));
		UIUtility.SetCircleRarityImgByCharId(_1, rarity, m_headBgIcon);
		int valueSafely = configDataCharacterInfo.PropertiesTemplateGroupIds.GetValueSafely(0, 0);
		int startLevel = CharPropertiesTemplateHelper.GetPropertiesTemplate(ConfigDataLoader.Instance.GetConfigDataCharPropertiesTemplate(valueSafely).Group, GameStaticVar.gamePlayer._0024uiD()).StartLevel;
		startLevel = ((startLevel > 0) ? startLevel : GameStaticVar.gamePlayer._0024uiD());
		m_levelText.text = startLevel.ToString();
		ActorSignCareerCtrl.SetInfo(_1, m_propertyDummy);
		m_yongBing.SetActiveSafely(_1: true);
	}
}
