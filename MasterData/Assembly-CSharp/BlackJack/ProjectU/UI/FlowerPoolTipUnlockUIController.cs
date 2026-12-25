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

	public void ShowView(string p1, ConditionInfo p2)
	{
		m_text.text = p1;
		bool flag = GameStaticVar.gamePlayer._0024BQD(p2, out var _);
		m_lvNum.SetToUIStateExtra(flag ? "Normal" : "Red");
	}
}
