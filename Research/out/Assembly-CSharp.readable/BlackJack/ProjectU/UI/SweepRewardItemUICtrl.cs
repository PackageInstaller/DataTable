using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class SweepRewardItemUICtrl : UIControllerBase
{
	private RewardItemWithTagUIController m_itemCtrl;

	[AutoBind("./ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dummy;

	public void Init()
	{
		GameObject p = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_rewardItemWithTagResPath), m_dummy.transform);
		m_itemCtrl = GameObjectUtility.AddControllerToGameObject<RewardItemWithTagUIController>(p);
		m_itemCtrl.Init();
		m_itemCtrl.ItemCtrl.RegisterDefaultItemClick();
	}

	public void UpdateItemInfo(BagItem p1, RewardItemWithTagUIController.ERewardState p2, bool p3)
	{
		m_itemCtrl.SetItemInfo(p1);
		m_itemCtrl.SetRewardState(p2);
		m_itemCtrl.ItemCtrl.SetItemCountStr(p3 ? $"<color=#C59E65FF>{p1.m_count}</color>" : p1.m_count.ToString());
	}
}
