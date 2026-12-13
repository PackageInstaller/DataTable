using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class RewardPreviewPanelItemUIController : UIControllerBase
{
	public CommonItemIconUIController m_itemIconCtrl;

	protected override void OnBindFiledsCompleted()
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath), transform);
		PrefabControllerCreater.CreateAllControllers(gameObject);
		m_itemIconCtrl = gameObject.GetComponent<CommonItemIconUIController>();
	}

	public void SetItemInfo(ItemInfo _1, bool _1 = true)
	{
		if (m_itemIconCtrl != null)
		{
			m_itemIconCtrl.SetItemInfo(_1, _1);
		}
	}

	public void RegisterDefaultItemClick()
	{
		if (m_itemIconCtrl != null)
		{
			m_itemIconCtrl.RegisterDefaultItemClick();
		}
	}
}
