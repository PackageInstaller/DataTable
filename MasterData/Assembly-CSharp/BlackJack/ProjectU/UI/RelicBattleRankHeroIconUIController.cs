using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RelicBattleRankHeroIconUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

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

	public void UpdateItem(CharSimpleInfo p1, bool p2, bool p3)
	{
		m_yongBing.SetActiveSafely(p2: false);
		m_relicTag.SetActiveSafely(p2: false);
		m_stateCtrl.SetToUIStateExtra((p1 == null) ? "None" : "Common");
		if (p1 != null)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1.CharId);
			Rarity rarity = configDataCharacterInfo.Rarity;
			m_headIcon.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterCircleHeadIconPath(configDataCharacterInfo.CharacterShowId));
			UIUtility.SetCircleRarityImgByCharId(p1.CharId, rarity, m_headBgIcon);
			m_levelText.text = p1.CharLevel.ToString();
			ActorSignCareerCtrl.SetInfo(p1.CharId, m_propertyDummy);
			m_yongBing.SetActiveSafely(!p3 & p2);
			m_relicTag.SetActiveSafely(p3);
		}
	}
}
