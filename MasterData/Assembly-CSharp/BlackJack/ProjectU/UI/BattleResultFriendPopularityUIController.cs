using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleResultFriendPopularityUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./LevelTitleText/LevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_numText;

	[AutoBind("./Text/NumText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_totalText;

	public void UpdateView(BattleResultDataCollection _1)
	{
		if (_1.friendAidRewardInfo == null)
		{
			this.SetActiveSafely(_1: false);
			return;
		}
		m_numText.text = _1.friendAidRewardInfo.Reputation.ToString();
		long num = GameStaticVar.gamePlayer._0024GJD(CurrencyType.CurrencyType_OldWorldCoin2);
		long num2 = GameStaticVar.gamePlayer._0024fID(CurrencyType.CurrencyType_OldWorldCoin2) + GameStaticVar.gamePlayer._0024GJD(CurrencyType.CurrencyType_OldWorldCoin2);
		m_totalText.text = $"{num}/{num2}";
		m_mainStateCtrl.SetToUIStateExtra("Show");
	}
}
