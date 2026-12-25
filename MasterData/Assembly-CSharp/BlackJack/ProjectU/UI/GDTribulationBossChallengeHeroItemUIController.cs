using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GDTribulationBossChallengeHeroItemUIController : UIControllerBase
{
	[AutoBind("./RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_headBgIcon;

	[AutoBind("./CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_headIcon;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_spStateCtrl;

	public void UpdateItem(int p1, bool p2)
	{
		Rarity rarity = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1).Rarity;
		m_headIcon.sprite = UIUtility.GetHeadIconWithSkin(p1);
		UIUtility.SetCircleRarityImgByCharId(p1, rarity, m_headBgIcon);
		m_spStateCtrl.SetToUIStateExtra((!p2) ? "Normal" : "SP");
	}
}
