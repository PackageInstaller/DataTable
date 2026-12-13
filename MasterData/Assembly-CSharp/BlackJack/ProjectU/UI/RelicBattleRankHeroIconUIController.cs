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

	public void UpdateItem(CharSimpleInfo _1, bool _1, bool _1)
	{
		m_yongBing.SetActiveSafely(_1: false);
		m_relicTag.SetActiveSafely(_1: false);
		m_stateCtrl.SetToUIStateExtra((_1 == null) ? "None" : "Common");
		if (_1 != null)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1.CharId);
			Rarity rarity = configDataCharacterInfo.Rarity;
			m_headIcon.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterCircleHeadIconPath(configDataCharacterInfo.CharacterShowId));
			UIUtility.SetCircleRarityImgByCharId(_1.CharId, rarity, m_headBgIcon);
			m_levelText.text = _1.CharLevel.ToString();
			ActorSignCareerCtrl.SetInfo(_1.CharId, m_propertyDummy);
			m_yongBing.SetActiveSafely(!_1 & _1);
			m_relicTag.SetActiveSafely(_1);
		}
	}
}
