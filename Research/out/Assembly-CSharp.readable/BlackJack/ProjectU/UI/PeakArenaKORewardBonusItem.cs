using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class PeakArenaKORewardBonusItem : UIControllerBase
{
	private CommonItemIconUIController m_ItemCtrl;

	[AutoBind("./EffectGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_itemBonusEftState;

	public void Show(bool p1)
	{
		m_itemBonusEftState.SetToUIStateExtra(p1 ? "Show" : "Close");
	}

	public void Create(ItemInfo p1)
	{
		if (m_ItemCtrl == null)
		{
			m_ItemCtrl = transform.GetComponentInChildren<CommonItemIconUIController>();
		}
		if (m_ItemCtrl == null)
		{
			CommonItemIconUIController commonItemIconUIController = null;
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath));
			PrefabControllerCreater.CreateAllControllers(gameObject);
			commonItemIconUIController = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(gameObject);
			commonItemIconUIController.Init();
			commonItemIconUIController.RegisterDefaultItemClick();
			_ = commonItemIconUIController.transform;
			gameObject.transform.SetParent(transform, worldPositionStays: false);
			m_ItemCtrl = commonItemIconUIController;
		}
		if (m_ItemCtrl != null)
		{
			m_ItemCtrl.SetItemInfo(p1, p1.Count > 0);
		}
	}
}
