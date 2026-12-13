using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SouShenCardGroupEditCharItemUIController : ScrollItemBaseUIController
{
	[AutoBind("./Root/CharacterGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_charQuality;

	[AutoBind("./Root/CharacterGroup/MaterialState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_haveStateCtrl;

	[AutoBind("./Root/CharacterGroup/FxSSRState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_fxSSRStateCtrl;

	[AutoBind("./Root/CharacterGroup/HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_headImg;

	[AutoBind("./Root/CharacterGroup/PropertyGroup/PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propertyDummy;

	public void UpdateView(int _1, int _1, ENSouShenCardGroupCardType _1)
	{
		ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1);
		ConfigDataSouShenCharacterCardInfo configDataSouShenCharacterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCharacterCardInfo(_1);
		ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataSouShenCharacterCardInfo.CharacterId);
		bool flag = SouShenCardGroupEditUtil.HaveCard(_1, _1);
		Rarity cardRarity = SouShenCardGroupEditUtil.GetCardRarity(_1, _1);
		string rarityStateName = UIUtility.GetRarityStateName(cardRarity, configDataSouShenCharacterCardInfo.CharacterId);
		m_haveStateCtrl.SetToUIStateExtra(flag ? "Normal" : "Gray");
		m_charQuality.SetToUIStateExtra(rarityStateName);
		m_fxSSRStateCtrl.SetToUIStateExtra((flag && cardRarity == Rarity.Rarity_SSR) ? "Show" : "Hide");
		m_headImg.sprite = UIUtility.GetHeadIconWithSkin(configDataSouShenCharacterCardInfo.CharacterId);
		ActorSignCareerCtrl.SetInfo(configDataSouShenCharacterCardInfo.CharacterId, m_propertyDummy);
	}
}
