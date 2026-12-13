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

	public void UpdateItem(int _1, bool _1)
	{
		Rarity rarity = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1).Rarity;
		m_headIcon.sprite = UIUtility.GetHeadIconWithSkin(_1);
		UIUtility.SetCircleRarityImgByCharId(_1, rarity, m_headBgIcon);
		m_spStateCtrl.SetToUIStateExtra((!_1) ? "Normal" : "SP");
	}
}
