using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class JiuRuTowerMoonUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	public bool IsUnlock { get; set; }

	public void UpdateItem(bool p1, bool p2, bool p3 = false)
	{
		m_stateCtrl.SetToUIStateExtra((!p1 | p3) ? "Close" : "Open", p2);
	}
}
