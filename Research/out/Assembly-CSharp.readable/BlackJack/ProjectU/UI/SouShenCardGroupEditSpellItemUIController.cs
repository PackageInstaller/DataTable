using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SouShenCardGroupEditSpellItemUIController : ScrollItemBaseUIController
{
	[AutoBind("./Root/SkillGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_charQuality;

	[AutoBind("./Root/SkillGroup/MaterialState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_haveStateCtrl;

	[AutoBind("./Root/SkillGroup/FxSSRState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_fxSSRStateCtrl;

	[AutoBind("./Root/SkillGroup/SkillImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_headImg;

	public void UpdateView(int p1, int p2, ENSouShenCardGroupCardType p3)
	{
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(p1);
		bool flag = SouShenCardGroupEditUtil.HaveCard(p1, p3);
		Rarity cardRarity = SouShenCardGroupEditUtil.GetCardRarity(p1, p3);
		string p4 = cardRarity switch
		{
			Rarity.Rarity_SR => "SR", 
			Rarity.Rarity_SSR => "SSR", 
			_ => "R", 
		};
		m_haveStateCtrl.SetToUIStateExtra(flag ? "Normal" : "Gray");
		m_charQuality.SetToUIStateExtra(p4);
		m_fxSSRStateCtrl.SetToUIStateExtra((flag && cardRarity == Rarity.Rarity_SSR) ? "Show" : "Hide");
		m_headImg.sprite = AssetUtility.GetSprite(configDataSouShenCardInfo.RealIcon);
	}
}
