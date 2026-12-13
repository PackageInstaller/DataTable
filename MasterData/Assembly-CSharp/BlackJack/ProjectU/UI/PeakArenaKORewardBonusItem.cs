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

	public void Show(bool _1)
	{
		m_itemBonusEftState.SetToUIStateExtra(_1 ? "Show" : "Close");
	}

	public void Create(ItemInfo _1)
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
			m_ItemCtrl.SetItemInfo(_1, _1.Count > 0);
		}
	}
}
