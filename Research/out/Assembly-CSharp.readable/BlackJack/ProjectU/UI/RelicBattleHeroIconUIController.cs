using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RelicBattleHeroIconUIController : UIControllerBase
{
	[AutoBind("./HeadBgIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_headBgIcon;

	[AutoBind("./HeadIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_headIcon;

	[AutoBind("./LevelRoot", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_levelRoot;

	[AutoBind("./LevelRoot/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propertyDummy;

	[AutoBind("./YongBing", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_yongBing;

	[AutoBind("./LingQi", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_relicTag;

	public void UpdateItem(int p1, bool p2, bool p3)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
		Rarity rarity = configDataCharacterInfo.Rarity;
		m_headIcon.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterCircleHeadIconPath(configDataCharacterInfo.CharacterShowId));
		UIUtility.SetCircleRarityImgByCharId(p1, rarity, m_headBgIcon);
		ActorSignCareerCtrl.SetInfo(p1, m_propertyDummy);
		m_yongBing.SetActiveSafely(p2);
		m_relicTag.SetActiveSafely(p3);
		m_levelRoot.SetActiveSafely(p2: false);
	}
}
