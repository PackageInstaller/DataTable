using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class AttackFinishRewardItemController : UIControllerBase
{
	private CommonItemIconUIController m_iconItemCtrl;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardDummy;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_iconItemCtrl = CommonItemIconUIController.CreateItemIcon(m_rewardDummy.transform, null);
	}

	public void SetItemInfo(BagItem p1)
	{
		m_iconItemCtrl.SetItemInfo(p1);
		m_iconItemCtrl.RegisterDefaultItemClick();
	}
}
