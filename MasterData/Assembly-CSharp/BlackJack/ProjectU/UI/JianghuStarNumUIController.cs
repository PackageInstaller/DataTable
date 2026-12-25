using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public class JianghuStarNumUIController : UIControllerBase
{
	[AutoBind("./StarGroup0", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_starGroup0;

	public void SetStarNumber(int p1)
	{
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024snD(p1);
		m_starGroup0.SetToUIStateExtra(staticActor._0024xgC().ToString());
	}
}
