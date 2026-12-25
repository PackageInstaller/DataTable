using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SouShenCardGroupEditMonsterItemUIController : ScrollItemBaseUIController
{
	[AutoBind("./Root/MonsterGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_charQuality;

	[AutoBind("./Root/MonsterGroup/MaterialState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_haveStateCtrl;

	[AutoBind("./Root/MonsterGroup/FxSSRState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_fxSSRStateCtrl;

	[AutoBind("./Root/MonsterGroup/MonsterImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_headImg;

	public void UpdateView(int p1, int p2, ENSouShenCardGroupCardType p3)
	{
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(p1);
		if (ConfigDataLoader.Instance.GetConfigDataSouShenMonsterCardInfo(p1) == null)
		{
			Debug.LogError("monsterCardInfo == null: " + p1);
			return;
		}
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
		string realIcon = configDataSouShenCardInfo.RealIcon;
		realIcon = (string.IsNullOrEmpty(realIcon) ? CharacterUtil.GetCharIcon(p1, p2: true) : realIcon);
		m_headImg.sprite = AssetUtility.GetSprite(realIcon);
	}
}
