using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CliqueRewardItemCtrl : UIControllerBase
{
	[AutoBind("./ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemroot;

	public void ShowItem(BagItem _1)
	{
		CommonItemIconUIController commonItemIconUIController = null;
		if (m_itemroot.childCount > 0)
		{
			commonItemIconUIController = m_itemroot.GetChild(0).GetComponent<CommonItemIconUIController>();
		}
		if (commonItemIconUIController == null)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath));
			PrefabControllerCreater.CreateAllControllers(gameObject);
			gameObject.transform.SetParent(m_itemroot, worldPositionStays: false);
			commonItemIconUIController = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(gameObject);
		}
		commonItemIconUIController.SetItemInfo(_1);
		commonItemIconUIController.RegisterDefaultItemClick();
	}
}
