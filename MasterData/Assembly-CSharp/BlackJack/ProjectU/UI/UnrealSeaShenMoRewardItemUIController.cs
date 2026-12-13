using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class UnrealSeaShenMoRewardItemUIController : UIControllerBase
{
	private ItemInfo m_itemInfo;

	private CommonItemIconUIController m_itemCtrl;

	[AutoBind("./Received", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_getObj;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardDummy;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		CommonItemIconUIController.CreateItemIcon(m_rewardDummy.transform, null);
	}

	public void Init()
	{
		m_itemCtrl = m_rewardDummy.GetComponentInChildren<CommonItemIconUIController>();
		if (m_itemCtrl != null)
		{
			m_itemCtrl.RegisterDefaultItemClick();
		}
	}

	public void UpdateItem(ItemInfo _1, bool _1)
	{
		m_itemInfo = _1;
		if (m_itemCtrl != null)
		{
			m_itemCtrl.SetItemInfo(_1);
		}
		m_getObj.SetActiveSafely(_1);
	}
}
