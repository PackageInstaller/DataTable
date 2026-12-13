using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class FlowerPoolTipUnlockUIController : UIControllerBase
{
	[AutoBind("./LvNum/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	[AutoBind("./LvNum", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_lvNum;

	public void ShowView(string _1, ConditionInfo _1)
	{
		m_text.text = _1;
		bool flag = GameStaticVar.gamePlayer._0024JkD(_1, out var _);
		m_lvNum.SetToUIStateExtra(flag ? "Normal" : "Red");
	}
}
