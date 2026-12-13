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

	public void UpdateView(int _1, int _1, ENSouShenCardGroupCardType _1)
	{
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1);
		bool flag = SouShenCardGroupEditUtil.HaveCard(_1, _1);
		Rarity cardRarity = SouShenCardGroupEditUtil.GetCardRarity(_1, _1);
		string text = cardRarity switch
		{
			Rarity.Rarity_SR => "SR", 
			Rarity.Rarity_SSR => "SSR", 
			_ => "R", 
		};
		m_haveStateCtrl.SetToUIStateExtra(flag ? "Normal" : "Gray");
		m_charQuality.SetToUIStateExtra(text);
		m_fxSSRStateCtrl.SetToUIStateExtra((flag && cardRarity == Rarity.Rarity_SSR) ? "Show" : "Hide");
		m_headImg.sprite = AssetUtility.GetSprite(configDataSouShenCardInfo.RealIcon);
	}
}
