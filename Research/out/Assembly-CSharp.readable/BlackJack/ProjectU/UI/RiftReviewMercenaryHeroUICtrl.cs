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

	public void ShowItem(int p1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
		Rarity rarity = configDataCharacterInfo.Rarity;
		m_headIcon.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterCircleHeadIconPath(configDataCharacterInfo.CharacterShowId));
		UIUtility.SetCircleRarityImgByCharId(p1, rarity, m_headBgIcon);
		int valueSafely = configDataCharacterInfo.PropertiesTemplateGroupIds.GetValueSafely(0, 0);
		int startLevel = CharPropertiesTemplateHelper.GetPropertiesTemplate(ConfigDataLoader.Instance.GetConfigDataCharPropertiesTemplate(valueSafely).Group, GameStaticVar.gamePlayer._0024wjD()).StartLevel;
		startLevel = ((startLevel > 0) ? startLevel : GameStaticVar.gamePlayer._0024wjD());
		m_levelText.text = startLevel.ToString();
		ActorSignCareerCtrl.SetInfo(p1, m_propertyDummy);
		m_yongBing.SetActiveSafely(p2: true);
	}
}
