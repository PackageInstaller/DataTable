using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldMapBackgroundUIController : UIControllerBase
{
	[AutoBind("./OwnershipState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_state;

	public void Refresh()
	{
		m_state.SetToUIStateExtra("Neutral", p2: true);
	}
}
