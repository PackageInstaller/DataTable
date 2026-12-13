using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class OldRegionRwdItemUIController : UIControllerBase
{
	public CommonItemIconUIController m_RwdItemCtrl;

	[AutoBind("./ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemRoot;

	public void ShowItem(BagItem _1)
	{
		if (m_RwdItemCtrl == null)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath));
			PrefabControllerCreater.CreateAllControllers(gameObject);
			gameObject.transform.SetParent(m_itemRoot.transform, worldPositionStays: false);
			m_RwdItemCtrl = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(gameObject);
		}
		m_RwdItemCtrl.SetItemInfo(_1, _1.m_count > 0);
		m_RwdItemCtrl.RegisterDefaultItemClick();
	}
}
