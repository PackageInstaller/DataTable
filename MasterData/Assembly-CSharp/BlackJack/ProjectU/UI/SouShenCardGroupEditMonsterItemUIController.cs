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

	public void UpdateView(int _1, int _1, ENSouShenCardGroupCardType _1)
	{
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1);
		if (ConfigDataLoader.Instance.GetConfigDataSouShenMonsterCardInfo(_1) == null)
		{
			Debug.LogError("monsterCardInfo == null: " + _1);
			return;
		}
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
		string realIcon = configDataSouShenCardInfo.RealIcon;
		realIcon = (string.IsNullOrEmpty(realIcon) ? CharacterUtil.GetCharIcon(_1, _1: true) : realIcon);
		m_headImg.sprite = AssetUtility.GetSprite(realIcon);
	}
}
