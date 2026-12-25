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

	public void UpdateView(int p1, int p2, ENSouShenCardGroupCardType p3)
	{
		ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(p1);
		ConfigDataSouShenCharacterCardInfo configDataSouShenCharacterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCharacterCardInfo(p1);
		ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataSouShenCharacterCardInfo.CharacterId);
		bool flag = SouShenCardGroupEditUtil.HaveCard(p1, p3);
		Rarity cardRarity = SouShenCardGroupEditUtil.GetCardRarity(p1, p3);
		string rarityStateName = UIUtility.GetRarityStateName(cardRarity, configDataSouShenCharacterCardInfo.CharacterId);
		m_haveStateCtrl.SetToUIStateExtra(flag ? "Normal" : "Gray");
		m_charQuality.SetToUIStateExtra(rarityStateName);
		m_fxSSRStateCtrl.SetToUIStateExtra((flag && cardRarity == Rarity.Rarity_SSR) ? "Show" : "Hide");
		m_headImg.sprite = UIUtility.GetHeadIconWithSkin(configDataSouShenCharacterCardInfo.CharacterId);
		ActorSignCareerCtrl.SetInfo(configDataSouShenCharacterCardInfo.CharacterId, m_propertyDummy);
	}
}
