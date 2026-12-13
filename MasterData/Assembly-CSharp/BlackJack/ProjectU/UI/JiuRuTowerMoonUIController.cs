using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class JiuRuTowerMoonUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	public bool IsUnlock { get; set; }

	public void UpdateItem(bool _1, bool _1, bool _1 = false)
	{
		m_stateCtrl.SetToUIStateExtra((!_1 | _1) ? "Close" : "Open", _1);
	}
}
