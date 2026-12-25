using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SoulStoneUIController : CommonItemIconUIController
{
	private SoulItemInfo m_soulStoneInfo;

	[AutoBindWithParent("../", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_slotStateCtrl;

	public SoulItemInfo SoulStoneInfo => m_soulStoneInfo;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemOrSoulStateCtrl.SetToUIStateExtra("Soul");
		m_stateCtrl.SetToUIStateExtra("SoulEquiped", p2: true);
	}

	public void UpdateSoulStoneInfo(SoulItemInfo p1)
	{
		m_soulLevelGroup.SetActiveSafely(p2: true);
		m_soulStoneInfo = p1;
		if (p1 == null)
		{
			m_slotStateCtrl.SetToUIStateExtra("Pattern");
			return;
		}
		m_slotStateCtrl.SetToUIStateExtra("Slot");
		SetItemInfo(p1, BattleHelper._0024EVb(), p3: false);
	}
}
