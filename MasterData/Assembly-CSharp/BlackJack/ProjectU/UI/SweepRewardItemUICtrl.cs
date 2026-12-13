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
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_rewardItemWithTagResPath), m_dummy.transform);
		m_itemCtrl = GameObjectUtility.AddControllerToGameObject<RewardItemWithTagUIController>(gameObject);
		m_itemCtrl.Init();
		m_itemCtrl.ItemCtrl.RegisterDefaultItemClick();
	}

	public void UpdateItemInfo(BagItem _1, RewardItemWithTagUIController.ERewardState _1, bool _1)
	{
		m_itemCtrl.SetItemInfo(_1);
		m_itemCtrl.SetRewardState(_1);
		m_itemCtrl.ItemCtrl.SetItemCountStr(_1 ? $"<color=#C59E65FF>{_1.m_count}</color>" : _1.m_count.ToString());
	}
}
